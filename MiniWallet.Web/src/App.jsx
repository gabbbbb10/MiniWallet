import { useSyncExternalStore } from 'react';
import { ApiUnavailable } from './screens/ApiUnavailable';
import {
    isApiUnavailable,
    subscribeToApiAvailability,
} from './services/apiAvailability';
import { getRoles, signOut } from './auth/session';
import AppSettings from './config';
import { usePath } from './hooks/usePath';
import { PlayerPortal } from './screens/PlayerPortal';
import { AdminPlayers } from './screens/AdminPlayers';
import { AdminPayouts } from './screens/AdminPayouts';

const transactionsEnabled = AppSettings.TransactionsEnabled;

export function App() {
    const path = usePath();
    const apiUnavailable = useSyncExternalStore(
        subscribeToApiAvailability,
        isApiUnavailable,
    );

    if (apiUnavailable) {
        return <ApiUnavailable />;
    }

    const roles = getRoles();
    const isAdmin = roles.includes('admin');
    const isPlayer = !isAdmin && roles.includes('player');
    const hasPortalAccess = isAdmin || isPlayer;

    const nav = isAdmin
        ? [
              ['/admin/players', 'Players'],
              ...(transactionsEnabled ? [['/admin/payouts', 'Payouts']] : []),
          ]
        : [
              ['/player', 'Overview'],
              ['/player/profile', 'Profile'],
              ...(transactionsEnabled
                  ? [['/player/history', 'Transaction history']]
                  : []),
          ];

    const currentPath = nav.some(([route]) => route === path)
        ? path
        : nav[0][0];

    let page;

    if (!hasPortalAccess) {
        page = (
            <>
                <h1>Access unavailable</h1>
                <p>Your account needs the player or admin realm role.</p>
            </>
        );
    } else if (isAdmin && currentPath === '/admin/payouts') {
        page = <AdminPayouts />;
    } else if (isAdmin) {
        page = <AdminPlayers />;
    } else {
        page = <PlayerPortal path={currentPath} />;
    }

    return (
        <div className="shell">
            <aside className="sidebar">
                <div className="brand">
                    Mini Wallet <small>{isAdmin ? 'Admin' : 'Player'}</small>
                </div>

                <nav aria-label="Portal navigation">
                    {hasPortalAccess && nav.map(([route, label]) => (
                        <a
                            key={route}
                            href={`#${route}`}
                            aria-current={currentPath === route ? 'page' : undefined}
                        >
                            {label}
                        </a>
                    ))}
                </nav>

                <button className="signout" onClick={() => void signOut()}>
                    Sign out
                </button>
            </aside>

            <main>{page}</main>
        </div>
    );
}