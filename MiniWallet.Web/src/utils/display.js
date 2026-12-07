export const currencies = ['USD', 'EUR', 'BTC'];
export function formatAmount(value, currency) {
    if (typeof value === 'number' && !Number.isSafeInteger(value))
        return 'Unavailable';
    const places = currency === 'BTC' ? 8 : 2;
    if (!/^-?\d+$/.test(String(value))) return 'Unavailable';
    const units = BigInt(value);
    const digits = (units < 0n ? -units : units).toString().padStart(places + 1, '0');
    return (units < 0n ? '−' : '') + digits.slice(0, -places) + '.' + digits.slice(-places);
}
export function toMinorUnits(value, currency) {
    console.log(value)
    const places = currency === 'BTC' ? 8 : 2;
    const match = /^(\d+)(?:\.(\d+))?$/.exec(value.trim());
    const amount = BigInt(match[1] + (match[2] || '').padEnd(places, '0'));
    return amount.toString();
}
export function message(error) {
    return error instanceof Error ? error.message : 'Something went wrong.';
}
