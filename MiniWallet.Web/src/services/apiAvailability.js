let unavailable = false;
const listeners = new Set();

export function subscribeToApiAvailability(listener) {
    listeners.add(listener);
    return () => listeners.delete(listener);
}

export function isApiUnavailable() {
    return unavailable;
}

export function markApiUnavailable() {
    if (unavailable) return;

    unavailable = true;
    listeners.forEach(listener => listener());
}