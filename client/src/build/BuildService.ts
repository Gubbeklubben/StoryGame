import type { StoryActMinimal, StoryFull } from "../types";
import apiFetch from "../utils/apiFetch";
import { getAuthHeaders } from "../utils/authHeaders";

const API_URL = import.meta.env.VITE_API_URL || '';

export const fetchStoryFull = async (storyId: number): Promise<StoryFull> => {
    return await apiFetch<StoryFull>(
        `${API_URL}/api/stories/${storyId}`,
        {
            method: 'GET',
            headers: getAuthHeaders()
        });
}

export const addNewStoryAct = async (storyId: number): Promise<StoryActMinimal> => {
    return await apiFetch<StoryActMinimal>(
        `${API_URL}/api/stories/${storyId}/story-acts`,
        {
            method: 'POST',
            headers: getAuthHeaders(),
            body: JSON.stringify({ title: 'New Act', description: '' })
        }
    );
}