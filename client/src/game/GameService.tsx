import type { Story } from "../types/game";
import type { Act, Choice } from "../types/act";
import { getAuthHeaders } from "../utils/authHeaders";
import apiFetch from "../utils/apiFetch";

const API_URL = import.meta.env.VITE_API_URL || '';


export const fetchStories = async (): Promise<Story[]> => {
    return apiFetch<Story[]>(`${API_URL}/api/stories`, { headers: getAuthHeaders() });
}

/**
 * Starts a new game (or restarts an old one) and returns the first act.
 */
export const startGame = async (storyId: string): Promise<Act> => {
    return apiFetch<Act>(`${API_URL}/api/game/start/${storyId}`, {
        method: 'POST',
        headers: getAuthHeaders()
    });
}

/**
 * Executes a choice and returns the next act.
 */
export const executeChoice = async (choice: Choice): Promise<Act> => {
    return apiFetch<Act>(`${API_URL}/api/game/execute-choice`, {
        method: 'POST',
        headers: getAuthHeaders(),
        body: JSON.stringify(choice)
    });
}