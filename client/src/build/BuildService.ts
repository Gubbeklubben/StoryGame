import type { ChoiceDto, CreateStoryDto, StoryActFullDto, StoryActMinimalDto, StoryFullDto, StoryMinimalDto, UpdateChoiceDto, UpdateStoryActDto, UpdateStoryDto } from '@/api';
import apiFetch from '../utils/apiFetch';
import { getAuthHeaders } from '../utils/authHeaders';

const API_URL = import.meta.env.VITE_API_URL || '';

export const createStory = async (data: CreateStoryDto): Promise<StoryMinimalDto> => {
    return await apiFetch<StoryMinimalDto>(
        `${API_URL}/api/stories`,
        {
            method: 'POST',
            headers: { 'Content-Type': 'application/json', ...getAuthHeaders() },
            body: JSON.stringify({
                title: data.title,
                description: data.description ?? null
            })
        });
}

export const fetchStoryFull = async (storyId: number): Promise<StoryFullDto> => {
    return await apiFetch<StoryFullDto>(
        `${API_URL}/api/stories/${storyId}`,
        {
            method: 'GET',
            headers: getAuthHeaders()
        });
}

export const addNewStoryAct = async (storyId: number): Promise<StoryActMinimalDto> => {
    return await apiFetch<StoryActMinimalDto>(
        `${API_URL}/api/stories/${storyId}/story-acts`,
        {
            method: 'POST',
            headers: getAuthHeaders(),
            body: JSON.stringify({ title: 'New Act', description: '' })
        }
    );
}

export const updateStory = async (storyId: number, data: UpdateStoryDto): Promise<void> => {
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

export const getStoryAct = async (storyId: number, storyActId: number): Promise<StoryActFullDto> => {
    const url = `${API_URL}/api/stories/${storyId}/story-acts/${storyActId}`;
    return apiFetch<StoryActFullDto>(url, {
        method: 'GET',
        headers: getAuthHeaders(),
    });
};

export const updateStoryAct = async (storyId: number, storyActId: number, data: UpdateStoryActDto): Promise<void> => {
    const url = `${API_URL}/api/stories/${storyId}/story-acts/${storyActId}`;
    await apiFetch(url, {
        method: 'PATCH',
        headers: getAuthHeaders(),
        body: JSON.stringify(data)
    });
};

export const deleteStoryAct = async (storyId: number, storyActId: number): Promise<void> => {
    const url = `${API_URL}/api/stories/${storyId}/story-acts/${storyActId}`;
    await apiFetch(url, {
        method: 'DELETE',
        headers: getAuthHeaders()
    });
};

export const addChoice = async (storyId: number, storyActId: number, choiceText: string): Promise<ChoiceDto> => {
    const url = `${API_URL}/api/stories/${storyId}/story-acts/${storyActId}/choices`;
    return apiFetch(url, {
        method: 'POST',
        headers: getAuthHeaders(),
        body: JSON.stringify({ text: choiceText })
    });
};

export const updateChoice = async (storyId: number, storyActId: number, choiceId: number, data: UpdateChoiceDto): Promise<void> => {
    const url = `${API_URL}/api/stories/${storyId}/story-acts/${storyActId}/choices/${choiceId}`;
    return apiFetch(url, {
        method: 'PUT',
        headers: getAuthHeaders(),
        body: JSON.stringify(data)
    });
};

export const deleteChoice = async (storyId: number, storyActId: number, choiceId: number): Promise<void> => {
    const url = `${API_URL}/api/stories/${storyId}/story-acts/${storyActId}/choices/${choiceId}`;
    return apiFetch(url, {
        method: 'DELETE',
        headers: getAuthHeaders(),
    });
};