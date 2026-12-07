import AppSettings from '../config';
import { createApiClient } from './httpClient';

const usersApi = createApiClient(AppSettings.UsersApiBaseUrl);

export const UsersService = () => {

    const getProfile = async (signal) => {
        const url = '/users/getByIdentity';
        const response = await usersApi.get(url, signal);
        return response;
    };

    const createProfile = async (displayName) => {
        const url = '/users/createProfile';
        const object = JSON.stringify({displayName});
        return await usersApi.post(url, object, {
         headers: { 'Content-Type': 'application/json' },
        });;
    };

    const updateProfile = async (displayName) => {
        const url = '/users/updateDisplayName';
        const object = JSON.stringify({displayName});
        return await usersApi.patch(url, object, {
         headers: { 'Content-Type': 'application/json' },
        });
    }

    const getProfileById = async (playerId) => {
        const url = '/users/getById';
        const object = JSON.stringify({playerId});
        return await usersApi.post(url, object, {
            headers: { 'Content-Type': 'application/json' },
        });
    }

    const getProfileByDisplayName = async (displayName) => {
        const url = '/users/getProfileByDisplayName';
        const object = JSON.stringify({displayName});
        return await usersApi.post(url, object, {
            headers: { 'Content-Type': 'application/json' },
        });
    }

  return { getProfile, createProfile, updateProfile, getProfileById, getProfileByDisplayName }
};

