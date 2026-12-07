import { createRoot } from 'react-dom/client';
import { App } from './App';
import { callbackUrl, initializeSession, signIn } from './auth/session';
import './styles.css';

const root = createRoot(document.getElementById('root'));
root.render(<main><p role="status">Opening sign-in…</p></main>);
initializeSession().then(authenticated => {
    if (authenticated)
        root.render(<App />);
    else
        root.render(<main><button onClick={() => void signIn()}>Sign in</button></main>);
}).catch(() => {
    root.render(<main><h1>Sign-in unavailable</h1><p>Check that Keycloak is running and the client allows this redirect URL.</p>
    <button onClick={() => location.assign(callbackUrl)}>Try again</button></main>);
});
