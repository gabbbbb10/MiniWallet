# Mini Wallet web

The React JavaScript app opens Keycloak sign-in, then shows the player or admin portal according to the realm roles. The player overview shows USD, EUR and BTC balances, and the Profile screen handles creating and editing the player's display name. Balance loading and retry work independently of the transaction feature flag.

## Run locally

1. Start Keycloak, SQL Server, Users API, and Wallet API.
2. Copy `.env.example` to `.env` and match the API base URLs to Swagger. Include `/api` or `/api/v1` in each base URL only if Swagger shows that prefix. Use `REACT_APP_API_BASE_URL` by itself when one gateway serves both APIs.
3. Run `npm.cmd ci` and `npm.cmd run dev` from Windows PowerShell, then open the URL printed by Vite. Run `npm.cmd run build` to build the production bundle.
4. For local HTTPS on port 5173, set `DEV_HTTPS=true` and supply the trusted localhost certificate and key through `DEV_HTTPS_CERT` and `DEV_HTTPS_KEY`.
5. In Keycloak's public `mini-wallet-web` client, enable Standard flow and S256 PKCE. Use the exact UI URL with a trailing slash for redirect and post-logout URIs and the UI origin without a slash for Web origins. If Vite uses HTTPS, add `https://localhost:5173/` and `https://localhost:5173` respectively. Allow the same UI origin in both APIs' CORS policy.

## Source layout

| Location | Responsibility |
| --- | --- |
| `src/config.js` | Reads Vite environment values, including `REACT_APP_*` |
| `src/auth/session.js` | Keycloak sign-in, sign-out, token refresh and role lookup |
| `src/services/httpClient.js` | Creates each Axios instance, requires HTTPS, attaches the bearer token and maps API errors |
| `src/services/usersService.js`, `walletService.js` | API paths and request bodies |
| `src/hooks/` | Profile and balance loading, provisioning polling, cancellation and retry |
| `src/screens/`, `src/components/` | Portal screens and reusable controls |

HTTPS encrypts request headers and bodies in transit. The browser receives public settings from `.env`, and the Keycloak adapter keeps its tokens in memory. Store service-account secrets only in backend configuration. For encrypted sign-in traffic as well, give Keycloak an HTTPS endpoint and set `REACT_APP_KEYCLOAK_URL` to it. The example uses the existing local HTTP Keycloak endpoint on port 8080.

The web app uses realm roles for navigation. Each API must independently validate the token signature, expiration, issuer and its own audience, then enforce roles and ownership. Verify both APIs directly with a player token and an admin token. Check for 401 on anonymous requests, 403 or 404 when a player tries to access another player's data, and success when an authorized admin performs the same read.

## API contract used by the UI

- Player profile uses GET, POST and PATCH on `/users/me`. A GET returning 404 opens profile creation. POST and PATCH return the saved profile. If the profile reports `walletProvisioningStatus: "pending"`, the UI polls the Users API until it becomes ready.
- Player balances use GET `/wallet/me/balances`. Admin lookup uses GET and PATCH `/users/{playerId}` and GET `/wallet/players/{playerId}/balances`. Balance responses are arrays of entries with `currency` and `balanceMinorUnits`. Use strings for amounts outside the safe JavaScript integer range.
- The existing transaction UI is behind `REACT_APP_ENABLE_TRANSACTIONS`. Its service methods use GET `/wallet/me/transactions`, GET `/wallet/players/{playerId}/transactions`, GET `/wallet/transactions/{transactionId}` and POST `/wallet/transactions`. History expects `items` and optional `nextCursor`. Writes send an `Idempotency-Key`.
