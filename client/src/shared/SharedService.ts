import type { StoryMinimalDto } from '@/api';
import apiFetch from '../utils/apiFetch';

const API_URL = import.meta.env.VITE_API_URL || '';

/**
 * Fetches all available stories.
 * Used by both Game and Build modes.
 */
export const fetchStories = async (): Promise<StoryMinimalDto[]> => {
    return apiFetch<StoryMinimalDto[]>(
        `${API_URL}/api/stories`,
        {
            method: 'GET',
        });
}
