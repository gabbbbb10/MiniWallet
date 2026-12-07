import { useState } from 'react';
import { ErrorNotice } from './ErrorNotice';
import { message } from '../utils/display';
import { UsersService } from '../services/usersService';

export function ProfileForm({ profile, onSaved }) {
    const [name, setName] = useState(profile?.displayName ?? '');
    const [busy, setBusy] = useState(false);
    const [status, setStatus] = useState('');
    const [error, setError] = useState('');
    const service = UsersService();

    const submitLabel = profile ? 'Save changes' : 'Create profile';

    async function submit(event) {
        event.preventDefault();

        if (busy) {
            return;
        }

        setBusy(true);
        setError('');
        setStatus('');

        try {
            const displayName = name.trim();
            const saved = profile
                ? await service.updateProfile(displayName)
                : await service.createProfile(displayName);

            onSaved(saved);
            setName(saved.displayName);
            setStatus('Profile saved.');
        } catch (error) {
            setError(message(error));
        } finally {
            setBusy(false);
        }
    }

    return (
        <form className="card form" onSubmit={submit}>
            <h2>{profile ? 'Edit profile' : 'Create your profile'}</h2>

            <label>
                Display name
                <input value={name} onChange={event => setName(event.target.value)}/>
            </label>

            <ErrorNotice error={error} />
            
            {status && (
                <p role="status" className="success">
                    {status}
                </p>
            )}

            <button disabled={busy}>
                {busy ? 'Saving…' : submitLabel}
            </button>
        </form>
    );
}