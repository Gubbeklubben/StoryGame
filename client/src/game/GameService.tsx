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
export const startGame = async (storyId: number): Promise<Act> => {
    return apiFetch<Act>(`${API_URL}/api/game/start`, {
        method: 'POST',
        headers: getAuthHeaders(),
        body: JSON.stringify(storyId)
    });
}

/**
 * Fetches the game state (i.e. the current act) from the server.
 */
export const getCurrentGameState = async (): Promise<Act> => {
    return apiFetch<Act>(`${API_URL}/api/game/game-state`, {
        method: 'GET',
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