import type { Story } from "../types/game";
import type { Act, Choice } from "../types/act";
import { getAuthHeaders } from "../utils/authHeaders";

const API_URL = import.meta.env.VITE_API_URL || '';


export const fetchStories = async (): Promise<Story[]> => {
    const response = await fetch(`${API_URL}/api/stories`, {
        headers: getAuthHeaders()
    });
    if (!response.ok) {
        throw new Error('Failed to fetch stories');
    }
    return response.json();
}

/**
 * Starts a new game (or restarts an old one) and returns the first act.
 */
export const startGame = async (storyId: string): Promise<Act> => {
    const res = await fetch(`${API_URL}/api/game/start/${storyId}`, {
        method: 'POST',
        headers: getAuthHeaders()
    });
    if (!res.ok) throw new Error(`${res.status} ${res.statusText}`);
    return res.json();
}

/**
 * Executes a choice and returns the next act.
 */
export const executeChoice = async (choice: Choice): Promise<Act> => {
    const res = await fetch(`${API_URL}/api/game/execute-choice`, {
        method: 'POST',
        headers: getAuthHeaders(),
        body: JSON.stringify(choice) 
    });

    if (!res.ok) {
        throw new Error(`Failed to execute choice: ${res.statusText}`);
    }
    
    return res.json();
}