import { useState } from 'react';
import AppSettings from '../config';
import { usePlayerProfile } from '../hooks/usePlayerProfile';
import { ErrorNotice } from '../components/ErrorNotice';
import { ProfileForm } from '../components/ProfileForm';
import { BalanceSection } from '../components/BalanceSection';
import { HistoryPanel } from '../components/HistoryPanel';
import { TransactionForm } from '../components/TransactionForm';

export function PlayerPortal({ path }) {
    const { profile, setProfile, error, reload } = usePlayerProfile();
    const [revision, setRevision] = useState(0);

    if (error) {
        return (
            <>
                <ErrorNotice error={error} />
                <button onClick={reload}>Retry profile</button>
            </>
        );
    }

    if (profile === undefined) {
        return <p role="status">Loading your profile…</p>;
    }

    if (profile === null) {
        return (
            <>
                <h1>Profile setup</h1>
                <ProfileForm onSaved={saved => {setProfile(saved);
                    if (saved.walletProvisioningStatus === 'pending') {
                        reload();
                    }

                     location.hash = '/player';
                }}
                />
            </>
        );
    }

    if (path === '/player/profile') {
        return (
            <>
                <h1>Profile</h1>
                <ProfileForm profile={profile} onSaved={saved => {setProfile(current => ({ ...current, ...saved }));}}
                />
            </>
        );
    }

    if (path === '/player/history' && AppSettings.TransactionsEnabled) {
        return (
            <>
                 <h1>Transaction history</h1>
                <HistoryPanel playerId={profile.playerId} />
            </>
        );
    }

    const pending = profile.walletProvisioningStatus === 'pending';

    return (
        <>
            <h1>Wallet overview</h1>
            <BalanceSection playerId={profile.playerId} pending={pending} refreshVersion={revision} />
            {!pending && AppSettings.TransactionsEnabled && (
                <div className="split">
                    <HistoryPanel key={revision} playerId={profile.playerId} title="Recent transactions"/>
                    <TransactionForm playerId={profile.playerId} onSaved={() => setRevision(value => value + 1)} />
                </div>
            )}
        </>
    );
}
