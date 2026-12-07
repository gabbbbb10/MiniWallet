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
    const [id, setId] = useState('');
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
            setProfile(await service.getProfile(Number(id)));
        }
        catch (error) {
            setError(message(error));
        }
        finally {
            setBusy(false);
        }
    }
    return <>
    <h1>Players</h1>
    <form className="card search" onSubmit={search}>
      <label>Player ID<input required type="number" min="1" max="2147483647" step="1" value={id} onChange={event => setId(event.target.value)}/></label>
      <button disabled={busy}>{busy ? 'Searching…' : 'Find player'}</button>
    </form>
    <ErrorNotice error={error}/>
    {profile && <>
      <h2>Player #{profile.playerId}</h2>
      <BalanceSection key={profile.playerId} playerId={profile.playerId}/>
      <div className="split">
        <ProfileForm key={profile.playerId} profile={profile} playerId={profile.playerId} onSaved={setProfile}/>
        {transactionsEnabled && <HistoryPanel key={profile.playerId} playerId={profile.playerId}/>}
      </div>
    </>}
  </>;
}
