import type { StoryActMinimal, StoryFull, StoryActFull, UpdateStoryDto } from '../types';
import apiFetch from '../utils/apiFetch';
import { getAuthHeaders } from '../utils/authHeaders';

const API_URL = import.meta.env.VITE_API_URL || '';

export const fetchStoryFull = async (storyId: number): Promise<StoryFull> => {
    return await apiFetch<StoryFull>(
        `${API_URL}/api/stories/${storyId}`,
        {
            method: 'GET',
            headers: getAuthHeaders()
        });
}

export const getStoryAct = async (
    storyId: number | string,
    storyActId: number | string
): Promise<StoryActFull> => {
    
    const url = `${API_URL}/api/stories/${storyId}/story-acts/${storyActId}`;
    
    return await apiFetch<StoryActFull>(url, {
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

export const updateStory = async (storyId: number, data: { title?: string; description?: string | null; }): Promise<void> => {
    await apiFetch(`${API_URL}/api/stories/${storyId}`,
        {
            method: 'PATCH',
            headers: { 'Content-Type': 'application/json', ...getAuthHeaders() },
            body: JSON.stringify({
                title: data.title ?? null,
                description: data.description ?? null
            })
        });
}

export const deleteStory = async (storyId: number): Promise<void> => {
    await apiFetch(`${API_URL}/api/stories/${storyId}`,
        {
            method: 'DELETE',
            headers: getAuthHeaders()
        });
}

export const setRootStoryAct = async (storyId: number, storyActId: number): Promise<void> => {
    await apiFetch(`${API_URL}/api/stories/${storyId}/root-story-act`,
        {
            method: 'PATCH',
            headers: { 'Content-Type': 'application/json', ...getAuthHeaders() },
            body: JSON.stringify(storyActId)
        });
}