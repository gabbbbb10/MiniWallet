import axios from 'axios';
import { getAccessToken } from '../auth/session';
import { markApiUnavailable } from './apiAvailability';

export class ApiError extends Error {
    constructor(status, message) {
        super(message);
        this.status = status;
    }
}

export function createApiClient(baseURL) {
    const client = axios.create({
        baseURL,
        timeout: 15000,
        allowAbsoluteUrls: false,
        headers: { Accept: 'application/json, application/problem+json' },
    });

    client.interceptors.request.use(async request => {
        if (new URL(client.getUri(request), window.location.origin).protocol !== 'https:')
            throw new Error('Configure an HTTPS API URL before sending authenticated requests.');
        request.headers.set('Authorization', 'Bearer ' + await getAccessToken());
        return request;
    });

    client.interceptors.response.use(response => response.data, error => 
        {
            if (axios.isCancel(error) || !axios.isAxiosError(error)) {
                throw error;
            }

            const { status, data } = error.response ?? {};

            if ((error.request && !error.response) || [502, 503, 504].includes(status)) {
                markApiUnavailable();
            }

            const validationMessage = Object.values(data?.errors ?? {})
                .flat()
                .find(value => typeof value === 'string' && value.trim());

            const message = [validationMessage, data?.detail, data?.error, data?.title]
                .find(value => typeof value === 'string' && value.trim());

            throw new ApiError(
                status,
                message || (status
                    ? `Request failed (${status}).`
                    : 'Could not reach the API. Check your connection and try again.')
            );
        }
    );
    return client;
}
