import type { LoginDto, RegisterDto, UserInfoDto } from '../types/auth';
import apiFetch from '../utils/apiFetch';
import { getAuthHeaders } from '../utils/authHeaders';

const API_URL = import.meta.env.VITE_API_URL || '';

export async function login(credentials: LoginDto): Promise<string> {
    return apiFetch(`${API_URL}/api/auth/login`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(credentials),
    });
}

export async function register(userData: RegisterDto): Promise<void> {
    await apiFetch(`${API_URL}/api/auth/register`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(userData),
    });
}

export async function getUserInfo(): Promise<UserInfoDto> {
    return apiFetch(`${API_URL}/api/auth/userinfo`, {
        method: 'GET',
        headers: getAuthHeaders(),
    });
}
