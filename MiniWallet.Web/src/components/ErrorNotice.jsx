

export function ErrorNotice({ error }) {
    return error ? <p className="notice error" role="alert">{error}</p> : null;
}
