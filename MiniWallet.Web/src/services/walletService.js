import AppSettings from '../config';
import { createApiClient } from './httpClient';

const walletApi = createApiClient(AppSettings.WalletApiBaseUrl);

export const WalletService = () => {

    const getBalances = async (playerId, signal) => {
        console.log(playerId)
        const url = '/wallet/getMyBalances';
        const object = JSON.stringify({playerId});
        return await walletApi.post(url, object, {
         headers: { 'Content-Type': 'application/json' },
        });
    };

    const getTransactionHistoryByPlayerId = async (playerId, cursor) => {
        const url = '/wallet/getTransactionHistoryByPlayerId';
        const object = JSON.stringify({playerId, cursor: cursor ?? 0});
        return await walletApi.post(url, object, {
         headers: { 'Content-Type': 'application/json' },
        });
    };

    const getTransaction = async (transactionId) => {
        const url = '/wallet/getTransaction';
        const object = JSON.stringify({transactionId: String(transactionId).trim()});
        return await walletApi.post(url, object, {
         headers: { 'Content-Type': 'application/json' },
        });
    };

    const submitTransaction = async (data, key) => {
        console.log(data)
        const url = '/wallet/submitTransaction';
        return walletApi.post(url, data, {
         headers: { 'Idempotency-Key': key },
        });
    };

    return { getBalances, getTransactionHistoryByPlayerId, getTransaction, submitTransaction };
};