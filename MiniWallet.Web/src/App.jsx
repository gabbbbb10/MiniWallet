import { useSyncExternalStore } from 'react';
import { ApiUnavailable } from './screens/ApiUnavailable';
import {isApiUnavailable, subscribeToApiAvailability,} from './services/apiAvailability';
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
        isApiUnavailable
    );

    if (apiUnavailable) {
        return <ApiUnavailable />;
    }

    const roles = getRoles();
    const player = roles.includes('player');
    const admin = roles.includes('admin');
    const adminView = admin && (!player || path.startsWith('/admin'));
    const currentPath = path || (adminView ? '/admin/players' : '/player');
    const nav = adminView
        ? [['/admin/players', 'Players'], ...(transactionsEnabled ? [['/admin/payouts', 'Payouts']] : [])]
        : [['/player', 'Overview'], ['/player/profile', 'Profile'], ...(transactionsEnabled ? [['/player/history', 'Transaction history']] : [])];
    return <div className="shell">
    <aside className="sidebar">
      <div className="brand">Mini Wallet <small>{adminView ? 'Admin' : 'Player'}</small></div>
      <nav aria-label="Portal navigation">
        {(player || admin) && nav.map(([route, label]) => <a key={route} href={'#' + route} aria-current={currentPath === route ? 'page' : undefined}>{label}</a>)}
        {player && admin && <a href={adminView ? '#/player' : '#/admin/players'}>{adminView ? 'Player portal' : 'Admin portal'}</a>}
      </nav>
      <button className="signout" onClick={() => void signOut()}>Sign out</button>
    </aside>
    <main>
      {!player && !admin ? <><h1>Access unavailable</h1><p>Your account needs the player or admin realm role.</p></>
            : adminView ? transactionsEnabled && currentPath === '/admin/payouts' ? <AdminPayouts /> : <AdminPlayers />
                : <PlayerPortal path={currentPath}/>}
    </main>
  </div>;
}
