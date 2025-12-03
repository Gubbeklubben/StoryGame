import type { ChoiceMinimalDto, GameStateDto } from '@/api';
import apiFetch from '../utils/apiFetch';

const API_URL = import.meta.env.VITE_API_URL || '';

/**
 * Starts a new game (or restarts an old one) and returns the first act.
 */
export const startGame = async (storyId: number): Promise<GameStateDto> => {
    return apiFetch<GameStateDto>(
        `${API_URL}/api/game/start`,
        {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(storyId)
        });
}

/**
 * Fetches the game state (i.e. the current act) from the server.
 */
export const getCurrentGameState = async (): Promise<GameStateDto> => {
    return apiFetch<GameStateDto>(
        `${API_URL}/api/game/game-state`,
        {
            method: 'GET',
        });
}

/**
 * Executes a choice and returns the next act.
 */
export const executeChoice = async (choice: ChoiceMinimalDto): Promise<GameStateDto> => {
    return apiFetch<GameStateDto>(
        `${API_URL}/api/game/execute-choice`,
        {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(choice)
        });
}