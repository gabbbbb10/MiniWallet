import { useState } from 'react';
import { signOut } from '../auth/session';

export function ApiUnavailable() {
    const [busy, setBusy] = useState(false);
    const [error, setError] = useState('');

    async function backToLogin() {
        setBusy(true);
        setError('');

        try {
            await signOut();
        } catch {
            setError('Could not open sign-in. Please try again.');
        } finally {
            setBusy(false);
        }
    }

    return (
        <main className="grid min-h-dvh w-full place-items-center bg-linear-to-b from-blue-100 via-blue-50 to-slate-50 px-5 py-10">
            <section
                className="flex w-full max-w-md flex-col items-center rounded-3xl border border-blue-100 bg-white px-7 py-9 text-center shadow-xl shadow-blue-950/10 sm:px-10"
                aria-labelledby="outage-title"
            >

                <h1 className="mt-4 mb-2 text-sm font-semibold text-blue-700">
                    Mini Wallet
                </h1>

                <h1
                    id="outage-title"
                    className="m-0! text-3xl! leading-tight! font-bold tracking-tight text-slate-900"
                >
                    Service temporarily unavailable
                </h1>

                <p className="mt-3 max-w-xs text-sm leading-relaxed text-slate-600">
                    We couldn’t connect to Mini Wallet. Please try again in a moment.
                </p>

                {error && (
                    <p className="mt-3 text-sm text-red-700" role="alert">
                        {error}
                    </p>
                )}

                <button
                    type="button"
                    onClick={backToLogin}
                    disabled={busy}
                    className="mt-6 inline-flex min-h-11 w-fit! self-center items-center justify-center gap-2 rounded-xl bg-blue-700 px-5 py-2.5 text-sm font-semibold text-white hover:bg-blue-800 focus-visible:outline-2 focus-visible:outline-offset-4 focus-visible:outline-blue-600 disabled:cursor-wait disabled:opacity-70"
                >
                    <span aria-hidden="true">←</span>
                    {busy ? 'Opening login…' : 'Back to login'}
                </button>
            </section>
        </main>
    );
}