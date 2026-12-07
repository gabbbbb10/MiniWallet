import { useEffect, useState } from 'react';
import { UsersService } from '../services/usersService';
import { message } from '../utils/display';

export function usePlayerProfile() {
    const [profile, setProfile] = useState();
    const [error, setError] = useState('');
    const [attempt, setAttempt] = useState(0);
    const service = UsersService();

    useEffect(() => {
    const abort = new AbortController();
    let timer;

    async function load() {
        try {
        const result = await service.getProfile(undefined, abort.signal);

        if (abort.signal.aborted) return;

        setProfile(result);
        setError('');

        if (result.walletProvisioningStatus === 'pending') {
            timer = window.setTimeout(load, 2000);
        }
        } catch (error) {
        if (abort.signal.aborted) return;

        if (error.status === 404) {
            setProfile(null);
        } else {
            setError(message(error));
        }
        }
    }

    void load();

    return () => {
        abort.abort();
        window.clearTimeout(timer);
    };
    }, [attempt]);

    function reload() {
        setError('');
        setAttempt(value => value + 1);
    }
    return { profile, setProfile, error, reload };
}
