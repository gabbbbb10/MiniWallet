import { useState } from 'react';
import { ErrorNotice } from '../components/ErrorNotice';
import { ProfileForm } from '../components/ProfileForm';
import { HistoryPanel } from '../components/HistoryPanel';
import { BalanceSection } from '../components/BalanceSection';
import { UsersService } from '../services/usersService';
import { message } from '../utils/display';
import AppSettings from '../config';
const transactionsEnabled = AppSettings.TransactionsEnabled;

export function AdminPlayers() {
    const [displayName, setDisplayName] = useState('');
    const [profile, setProfile] = useState();
    const [error, setError] = useState('');
    const [busy, setBusy] = useState(false);
    const service = UsersService();
    async function search(event) {
        event.preventDefault();
        setError('');
        setProfile(undefined);
        setBusy(true);
        try {
            setProfile(await service.getProfileByDisplayName(displayName));
        }
        catch (error) {
            setError(message(error));
        }
        finally {
            setBusy(false);
        }
    }
    function clearSearch() {
      setDisplayName('');
      setProfile(undefined);
      setError('');
    } 
    return <>
    <h1>Players</h1>
    <form className="card mb-5! p-4! sm:p-5!" onSubmit={search}>
        <div className="grid gap-3 sm:grid-cols-[minmax(0,18rem)_auto] sm:items-end sm:justify-start">
            <label htmlFor="player-id" className="grid ">
                <span>Player Display Name</span>
                <input id="player-id" step="1" placeholder="Enter a player name" value={displayName}
                  onChange={event => setDisplayName(event.target.value)}
                />
            </label>

            <div className="flex items-center gap-2">
                <button type="submit" disabled={busy || !displayName}
                 className="m-0! inline-flex h-11! w-auto! items-center justify-center px-4! py-0! text-sm! whitespace-nowrap"
                >
                  {busy ? 'Searching…' : 'Find player'}
                </button>

                <button type="button"  onClick={clearSearch} disabled={busy || (!displayName && !profile && !error)}
                    className="secondary m-0! inline-flex h-11! w-auto! items-center justify-center px-4! py-0! text-sm!"
                >
                  Clear
                </button>
            </div>
        </div>
    </form>
    <ErrorNotice error={error}/>
    {profile && <>
    <section key={profile.playerId} aria-labelledby="selected-player-name" className="mt-5 overflow-hidden rounded-2xl border border-blue-200 bg-blue-50/50">
        <header className="flex items-center gap-3 border-b border-blue-200 bg-blue-50 px-4 py-4 sm:px-6">
            <span aria-hidden="true" className="grid size-10 shrink-0 place-items-center rounded-lg bg-blue-100 font-semibold text-blue-700">
                {profile.displayName?.trim().charAt(0).toUpperCase() || 'P'}
            </span>

            <div className="min-w-0">
                <h2 id="selected-player-name" className="m-0! wrap-break-word text-lg! font-semibold text-slate-900" >
                    {profile.displayName?.trim() || 'Player'}
                </h2>
                <p className="m-0! text-sm text-slate-600">
                    Player ID #{profile.playerId}
                </p>
            </div>
        </header>

        <div className="grid gap-0 p-4 sm:p-6">
            <BalanceSection playerId={profile.playerId} />
            {transactionsEnabled && (<div className="min-w-0"> <HistoryPanel playerId={profile.playerId} /> </div>)}
     
        </div>
    </section>
    </>}
  </>;
}
