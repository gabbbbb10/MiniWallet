import { currencies, formatAmount } from '../utils/display';

export function BalanceCards({ balances }) {
    const names = { USD: 'US Dollar', EUR: 'Euro', BTC: 'Bitcoin' };
    const symbols = { USD: '$', EUR: '€', BTC: '₿' };

    return (
        <div className="balances">
            {currencies.map(currency => {
                const balance = balances.find(item => item.currency === currency);
                const amount = balance
                    ? `${currency} ${formatAmount(balance.balanceMinorUnits, currency)}`
                    : '—';

                return (
                    <section key={currency} className="card balance">
                        <div className="balance-label">
                            <span aria-hidden="true">{symbols[currency]}</span>
                            {names[currency]}
                        </div>

                        <strong>{amount}</strong>
                    </section>
                );
            })}
        </div>
    );
}