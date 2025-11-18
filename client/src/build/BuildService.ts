import type {
    ChoiceDto,
    CreateStoryDto,
    CreateStoryActDto,
    StoryActFullDto,
    StoryActMinimalDto,
    StoryFullDto,
    StoryMinimalDto,
    UpdateChoiceDto,
    UpdateStoryActDto,
    UpdateStoryDto
} from '@/api';
import apiFetch from '../utils/apiFetch';
import { getAuthHeaders } from '../utils/authHeaders';

const API_URL = import.meta.env.VITE_API_URL || '';

export const createStory = async (data: CreateStoryDto): Promise<StoryMinimalDto> => {
    return await apiFetch<StoryMinimalDto>(
        `${API_URL}/api/stories`,
        {
            method: 'POST',
            headers: { 'Content-Type': 'application/json', ...getAuthHeaders() },
            body: JSON.stringify(data)
        });
}

export const getStory = async (storyId: number): Promise<StoryFullDto> => {
    return await apiFetch<StoryFullDto>(
        `${API_URL}/api/stories/${storyId}`,
        {
            method: 'GET',
            headers: getAuthHeaders()
        });
}

export const updateStory = async (storyId: number, data: UpdateStoryDto): Promise<void> => {
    await apiFetch(`${API_URL}/api/stories/${storyId}`,
        {
            method: 'PATCH',
            headers: { 'Content-Type': 'application/json', ...getAuthHeaders() },
            body: JSON.stringify(data)
        });
}

export const deleteStory = async (storyId: number): Promise<void> => {
    await apiFetch(`${API_URL}/api/stories/${storyId}`,
        {
            method: 'DELETE',
            headers: getAuthHeaders()
        });
}

export const addStoryAct = async (storyId: number, data: CreateStoryActDto): Promise<StoryActMinimalDto> => {
    return await apiFetch<StoryActMinimalDto>(
        `${API_URL}/api/stories/${storyId}/story-acts`,
        {
            method: 'POST',
            headers: getAuthHeaders(),
            body: JSON.stringify(data)
        }
    );
}

export const getAllStoryActs = async (storyId: number): Promise<StoryActMinimalDto[]> => {
    const url = `${API_URL}/api/stories/${storyId}/story-acts`;
    return apiFetch<StoryActMinimalDto[]>(url, {
        method: 'GET',
        headers: getAuthHeaders(),
    });
};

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
        method: 'PATCH',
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