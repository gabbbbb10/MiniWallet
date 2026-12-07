import Keycloak from 'keycloak-js';
import AppSettings from '../config';

const keycloak = new Keycloak({
    url: AppSettings.KeycloakUrl,
    realm: AppSettings.KeycloakRealm,
    clientId: AppSettings.KeycloakClientId,
});

export const callbackUrl = new URL('/', window.location.origin).href;

export const initializeSession = () => keycloak.init({
    onLoad: 'login-required',
    pkceMethod: 'S256',
    redirectUri: callbackUrl,
    checkLoginIframe: false,
});

export const signIn = () => keycloak.login({ redirectUri: callbackUrl });
export const signOut = () => keycloak.logout({ redirectUri: callbackUrl });
export const getRoles = () => keycloak.realmAccess?.roles ?? [];

export async function getAccessToken() {
    try {
        await keycloak.updateToken(30);
    } catch {
        throw new Error('Could not refresh your session. Sign in again if the problem persists.');
    }
    if (!keycloak.token)
        throw new Error('Sign in to continue.');
    return keycloak.token;
}
