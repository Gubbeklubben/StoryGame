import type { Story } from "../types/game";

const API_URL = import.meta.env.VITE_API_URL || '';


export const fetchStories = async (): Promise<Story[]> => {
    const response = await fetch(`${API_URL}/api/Game/StoryList`);
    if (!response.ok) {
        throw new Error('Failed to fetch stories');
    }
    const stories = await response.json();
    return stories;
}