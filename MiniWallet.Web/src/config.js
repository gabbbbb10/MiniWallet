const env = import.meta.env;

const AppSettings = {
    UsersApiBaseUrl: env.REACT_APP_USERS_API_BASE_URL,
    WalletApiBaseUrl: env.REACT_APP_WALLET_API_BASE_URL,
    KeycloakUrl: env.REACT_APP_KEYCLOAK_URL,
    KeycloakRealm: env.REACT_APP_KEYCLOAK_REALM,
    KeycloakClientId: env.REACT_APP_KEYCLOAK_CLIENT_ID ,
    TransactionsEnabled: env.REACT_APP_ENABLE_TRANSACTIONS,
};

export default AppSettings;
