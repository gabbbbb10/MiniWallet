-------------------------------------------------------------------------
-- Database setup
-------------------------------------------------------------------------

IF DB_ID(N'MiniWalletDb') IS NULL
BEGIN
    CREATE DATABASE MiniWalletDb;
END;
GO

USE MiniWalletDb;
GO

SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
GO

-------------------------------------------------------------------------
-- Tables, schema updates, and indexes
-------------------------------------------------------------------------

IF OBJECT_ID(N'dbo.PlayerProfiles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PlayerProfiles
    (
        PlayerId INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_PlayerProfiles PRIMARY KEY,
        Issuer NVARCHAR(512) COLLATE Latin1_General_100_BIN2 NOT NULL,
        Subject NVARCHAR(255) COLLATE Latin1_General_100_BIN2 NOT NULL,
        DisplayName NVARCHAR(100) NOT NULL,
        CreatedAtUtc DATETIME2(3) NOT NULL
            CONSTRAINT DF_PlayerProfiles_CreatedAtUtc DEFAULT SYSUTCDATETIME(),

        CONSTRAINT UQ_PlayerProfiles_Issuer_Subject UNIQUE (Issuer, Subject)
    );
END;
GO

IF OBJECT_ID(N'dbo.Wallets', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Wallets
    (
        WalletId INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_Wallets PRIMARY KEY,
        PlayerId INT NOT NULL,
        Currency CHAR(3) NOT NULL,
        BalanceMinorUnits BIGINT NOT NULL
            CONSTRAINT DF_Wallets_Balance DEFAULT (0),

        CONSTRAINT UQ_Wallets_PlayerId_Currency UNIQUE (PlayerId, Currency),
        CONSTRAINT CK_Wallets_Currency CHECK (Currency IN ('USD', 'EUR', 'BTC')),
        CONSTRAINT CK_Wallets_Balance CHECK (BalanceMinorUnits >= 0)
    );
END;
GO

IF OBJECT_ID(N'dbo.WalletTransactions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.WalletTransactions
    (
        TransactionId BIGINT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_WalletTransactions PRIMARY KEY,

        WalletId INT NOT NULL,
        [Type] VARCHAR(20) NOT NULL,
        AmountMinorUnits BIGINT NOT NULL,

        CreatedAtUtc DATETIME2(3) NOT NULL
            CONSTRAINT DF_WalletTransactions_CreatedAtUtc
            DEFAULT SYSUTCDATETIME(),

        CONSTRAINT FK_WalletTransactions_Wallets
            FOREIGN KEY (WalletId) REFERENCES dbo.Wallets (WalletId),

        CONSTRAINT CK_WalletTransactions_Amount
            CHECK (AmountMinorUnits > 0)
    );

    CREATE INDEX IX_WalletTransactions_WalletId_TransactionId
        ON dbo.WalletTransactions (WalletId, TransactionId DESC);
END;
GO

IF COL_LENGTH(N'dbo.WalletTransactions', N'BetRequestKey') IS NULL
BEGIN
    ALTER TABLE dbo.WalletTransactions
        ADD BetRequestKey UNIQUEIDENTIFIER NULL;
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.WalletTransactions', N'U')
      AND name = N'UX_WalletTransactions_WalletId_BetRequestKey'
)
BEGIN
    CREATE UNIQUE INDEX UX_WalletTransactions_WalletId_BetRequestKey
        ON dbo.WalletTransactions (WalletId, BetRequestKey)
        WHERE BetRequestKey IS NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.WalletTransactions')
      AND name = N'UX_WalletTransactions_WalletId_BetRequestKey'
)
BEGIN
    CREATE UNIQUE INDEX UX_WalletTransactions_WalletId_BetRequestKey
        ON dbo.WalletTransactions (WalletId, BetRequestKey)
        WHERE BetRequestKey IS NOT NULL;
END;
GO

-------------------------------------------------------------------------
-- Stored procedures
-------------------------------------------------------------------------

CREATE OR ALTER PROCEDURE dbo.PlayerProfile_GetOrCreate
    @Issuer NVARCHAR(512),
    @Subject NVARCHAR(255),
    @DisplayName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @PlayerId INT;
    DECLARE @SavedDisplayName NVARCHAR(100);

    BEGIN TRANSACTION;

    SELECT
        @PlayerId = PlayerId,
        @SavedDisplayName = DisplayName
    FROM dbo.PlayerProfiles WITH (UPDLOCK, HOLDLOCK)
    WHERE Issuer = @Issuer AND Subject = @Subject;

    IF @PlayerId IS NULL
    BEGIN
        INSERT INTO dbo.PlayerProfiles (Issuer, Subject, DisplayName)
        VALUES (@Issuer, @Subject, @DisplayName);

        SET @PlayerId = CONVERT(INT, SCOPE_IDENTITY());
        SET @SavedDisplayName = @DisplayName;
    END;

    COMMIT TRANSACTION;

    SELECT @PlayerId AS PlayerId, @SavedDisplayName AS DisplayName;
END;
GO

CREATE OR ALTER PROCEDURE dbo.PlayerProfile_GetByIdentity
    @Issuer NVARCHAR(512),
    @Subject NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT PlayerId, DisplayName
    FROM dbo.PlayerProfiles
    WHERE Issuer = @Issuer AND Subject = @Subject;
END;
GO

CREATE OR ALTER PROCEDURE dbo.PlayerProfile_UpdateDisplayName
    @Issuer NVARCHAR(512),
    @Subject NVARCHAR(255),
    @DisplayName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.PlayerProfiles
    SET DisplayName = @DisplayName
    OUTPUT inserted.PlayerId, inserted.DisplayName
    WHERE Issuer = @Issuer AND Subject = @Subject;
END;
GO

CREATE OR ALTER PROCEDURE dbo.PlayerProfile_GetById
    @PlayerId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT PlayerId, DisplayName
    FROM dbo.PlayerProfiles
    WHERE PlayerId = @PlayerId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.PlayerProfile_UpdateDisplayNameById
    @PlayerId INT,
    @DisplayName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.PlayerProfiles
    SET DisplayName = @DisplayName
    OUTPUT inserted.PlayerId, inserted.DisplayName
    WHERE PlayerId = @PlayerId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Wallet_EnsureForPlayer
    @PlayerId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    INSERT INTO dbo.Wallets (PlayerId, Currency)
    SELECT @PlayerId, supported.Currency
    FROM (VALUES ('USD'), ('EUR'), ('BTC')) AS supported(Currency)
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.Wallets AS wallet WITH (UPDLOCK, HOLDLOCK)
        WHERE wallet.PlayerId = @PlayerId
          AND wallet.Currency = supported.Currency
    );
END;
GO

CREATE OR ALTER PROCEDURE dbo.Wallet_GetBalancesByPlayerId
    @PlayerId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Currency, BalanceMinorUnits
    FROM dbo.Wallets
    WHERE PlayerId = @PlayerId
    ORDER BY Currency;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Wallet_GetHistoryByPlayerId
    @PlayerId INT,
    @BeforeTransactionId BIGINT = NULL,
    @Take INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@Take)
        t.TransactionId,
        t.[Type],
        w.Currency,
        t.AmountMinorUnits
    FROM dbo.WalletTransactions AS t
    INNER JOIN dbo.Wallets AS w ON w.WalletId = t.WalletId
    WHERE w.PlayerId = @PlayerId
      AND (@BeforeTransactionId IS NULL
	       OR @BeforeTransactionId = 0
           OR t.TransactionId < @BeforeTransactionId)
    ORDER BY t.TransactionId DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Wallet_GetHistoryByPlayerId
    @PlayerId INT,
    @BeforeTransactionId BIGINT = NULL,
    @Take INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@Take)
        t.TransactionId,
        t.[Type],
        w.Currency,
        t.AmountMinorUnits
    FROM dbo.WalletTransactions AS t
    INNER JOIN dbo.Wallets AS w
        ON w.WalletId = t.WalletId
    WHERE w.PlayerId = @PlayerId
      AND (@BeforeTransactionId IS NULL
           OR t.TransactionId < @BeforeTransactionId)
    ORDER BY t.TransactionId DESC;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].WalletTransaction_PlaceBet
    @PlayerId INT,
    @Currency VARCHAR(3),
    @AmountMinorUnits BIGINT,
    @Type VARCHAR(5),
    @IdempotencyKey UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @AmountMinorUnits IS NULL OR @AmountMinorUnits <= 0
        THROW 50001, 'Stake must be greater than zero.', 1;

    IF @IdempotencyKey IS NULL
        THROW 50005, 'Idempotency key is required.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @WalletId INT;
        DECLARE @TransactionId BIGINT;
        DECLARE @ExistingAmount BIGINT;

        -- Serialize bets against this wallet, including retries.
        SELECT @WalletId = WalletId
        FROM dbo.Wallets WITH (UPDLOCK, HOLDLOCK)
        WHERE PlayerId = @PlayerId AND Currency = @Currency;

        IF @WalletId IS NULL
            THROW 50002, 'Wallet not found.', 1;

        SELECT
            @TransactionId = TransactionId,
            @ExistingAmount = AmountMinorUnits
        FROM dbo.WalletTransactions
        WHERE WalletId = @WalletId AND BetRequestKey = @IdempotencyKey;

        IF @TransactionId IS NOT NULL AND @ExistingAmount <> @AmountMinorUnits
            THROW 50004, 'Idempotency key was already used with a different stake.', 1;

        IF @TransactionId IS NULL
        BEGIN
            IF @Type = 'WIN'
            BEGIN
                UPDATE dbo.Wallets
                SET BalanceMinorUnits = BalanceMinorUnits + @AmountMinorUnits
                WHERE WalletId = @WalletId
            END
            ELSE IF @Type = 'BET'
            BEGIN
                UPDATE dbo.Wallets
                SET BalanceMinorUnits = BalanceMinorUnits - @AmountMinorUnits
                WHERE WalletId = @WalletId
                  AND BalanceMinorUnits >= @AmountMinorUnits;
            END

            IF @@ROWCOUNT = 0
                THROW 50003, 'Insufficient balance.', 1;

            INSERT INTO dbo.WalletTransactions
                (WalletId, [Type], AmountMinorUnits, BetRequestKey)
            VALUES
                (@WalletId, @Type, @AmountMinorUnits, @IdempotencyKey);

            SET @TransactionId = CONVERT(BIGINT, SCOPE_IDENTITY());
        END;

        COMMIT TRANSACTION;

        SELECT
            TransactionId,
            [Type],
            @Currency AS Currency,
            AmountMinorUnits
        FROM dbo.WalletTransactions
        WHERE TransactionId = @TransactionId;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.WalletTransaction_GetBetById
    @TransactionId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CONVERT(VARCHAR(20), t.TransactionId) AS TransactionId,
        w.PlayerId,
        t.[Type],
        w.Currency,
        pp.displayName,
        CONVERT(VARCHAR(20), t.AmountMinorUnits) AS AmountMinorUnits
    FROM dbo.WalletTransactions AS t
    INNER JOIN dbo.Wallets AS w ON w.WalletId = t.WalletId
    INNER JOIN dbo.PlayerProfiles as pp ON pp.PlayerId = w.PlayerId
    WHERE t.TransactionId = @TransactionId
      AND t.[Type] = 'BET';
END;
GO

CREATE OR ALTER PROCEDURE PROCEDURE dbo.PlayerProfile_UpdateDisplayName
    @Issuer NVARCHAR(512),
    @Subject NVARCHAR(255),
    @DisplayName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.PlayerProfiles
    SET DisplayName = @DisplayName
    OUTPUT inserted.PlayerId, inserted.DisplayName
    WHERE Issuer = @Issuer AND Subject = @Subject;
END;
GO;