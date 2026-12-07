# Mini Wallet

## Run locally

1. Start Docker Desktop. In the repo root, create an untracked `.env` with `MINIWALLET_SQL_SA_PASSWORD` and `MINIWALLET_USERS_CLIENT_SECRET`. On a fresh import, choose a local service secret as the initial value. If reusing SQL data, use the existing SQL password.
2. If you need the local HTTPS certificates, install mkcert and run:

   ```powershell
   mkcert -install
   New-Item -ItemType Directory -Force .\miniwallet-web\.certs | Out-Null
   mkcert -cert-file .\miniwallet-web\.certs\localhost.pem -key-file .\miniwallet-web\.certs\localhost-key.pem localhost 127.0.0.1 ::1
   ```

3. From the repo root, run one command to build and start the full stack:

   ```powershell
   docker compose up --build -d
   ```

   Compose builds React, the Users API, and the Wallet API. It starts Keycloak, Mailpit, and SQL Server, and runs the SQL initializer before starting the APIs. Visual Studio can stay closed.

## Sync the Users API client secret

1. Open [Keycloak](http://localhost:8080/admin/) and sign in with the local Compose bootstrap credentials, **admin / mini-wallet-local-admin**.
2. Select **Mini-Wallet → Clients → mini-wallet-users-service → Credentials**. Copy the current **Client secret**.
3. In the repo-root `.env`, replace `MINIWALLET_USERS_CLIENT_SECRET` with that value. Run `docker compose up -d --force-recreate users-api` so the Users API reads it.

## Try it out

**Player:** Open [Mini Wallet](https://localhost:5173/), choose **Register**, and create a test account such as `demo-player` with `demo-player@example.test`. Open the verification link in [Mailpit](http://localhost:8025/), then sign in and create a profile. Confirm USD, EUR, and BTC balances start at zero.

**Admin:**

1. Sign in to the [Keycloak Admin Console](http://localhost:8080/admin/) using the bootstrap credentials above and select **Mini-Wallet**.
2. Go to **Users → Create new user**. Create `demo-admin` with an email address and enable **Email verified** for this local test.
3. Open **Credentials → Set password**, enter a password, and turn **Temporary** off.
4. Go to **Role mapping → Assign role → Filter by realm roles**, select **admin**, and click **Assign**. Select the directly assigned `default-roles-mini-wallet` role and click **Unassign** if it is listed.
5. Sign out of the player session and sign in to Mini Wallet as `demo-admin`. Find the test player and view their balances and history.

## Fund a test wallet

In the local `MiniWalletDb` database, find the test player's `PlayerId`:

```sql
SELECT PlayerId, DisplayName FROM dbo.PlayerProfiles;
```

Use that ID to find the `WalletId` for the currency you want to test:

```sql
SELECT WalletId, PlayerId, Currency, BalanceMinorUnits
FROM dbo.Wallets
WHERE PlayerId = 123; -- Replace with the test player's PlayerId.
```

Set the balance for that wallet. For example, `100` minor units gives a USD wallet `1.00 USD`. This sets the balance directly without creating a transaction history entry.

```sql
UPDATE dbo.Wallets
SET BalanceMinorUnits = 100
WHERE WalletId = 456; -- Replace with the selected WalletId.
```

## Assumptions and cuts

- Test accounts are created during setup. Wallets start at zero and can be funded manually for the local demo.
- Unit tests were deferred to stay within the 8–10 hour take-home timebox.
- Wallet provisioning is synchronous. A load-balanced deployment and a durable background retry worker were outside the scope of this submission.
