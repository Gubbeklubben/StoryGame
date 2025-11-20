import type {
    ChoiceDto,
    CreateStoryDto,
    CreateActDto,
    ActFullDto,
    ActMinimalDto,
    StoryFullDto,
    StoryMinimalDto,
    UpdateChoiceDto,
    UpdateActDto,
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

export const addAct = async (storyId: number, data: CreateActDto): Promise<ActMinimalDto> => {
    return await apiFetch<ActMinimalDto>(
        `${API_URL}/api/stories/${storyId}/acts`,
        {
            method: 'POST',
            headers: getAuthHeaders(),
            body: JSON.stringify(data)
        }
    );
}

export const getAllActs = async (storyId: number): Promise<ActMinimalDto[]> => {
    const url = `${API_URL}/api/stories/${storyId}/acts`;
    return apiFetch<ActMinimalDto[]>(url, {
        method: 'GET',
        headers: getAuthHeaders(),
    });
};

export const getAct = async (storyId: number, actId: number): Promise<ActFullDto> => {
    const url = `${API_URL}/api/stories/${storyId}/acts/${actId}`;
    return apiFetch<ActFullDto>(url, {
        method: 'GET',
        headers: getAuthHeaders(),
    });
};

export const updateAct = async (storyId: number, actId: number, data: UpdateActDto): Promise<void> => {
    const url = `${API_URL}/api/stories/${storyId}/acts/${actId}`;
    await apiFetch(url, {
        method: 'PATCH',
        headers: getAuthHeaders(),
        body: JSON.stringify(data)
    });
};

export const deleteAct = async (storyId: number, actId: number): Promise<void> => {
    const url = `${API_URL}/api/stories/${storyId}/acts/${actId}`;
    await apiFetch(url, {
        method: 'DELETE',
        headers: getAuthHeaders()
    });
};

export const addChoice = async (storyId: number, actId: number, choiceText: string): Promise<ChoiceDto> => {
    const url = `${API_URL}/api/stories/${storyId}/acts/${actId}/choices`;
    return apiFetch(url, {
        method: 'POST',
        headers: getAuthHeaders(),
        body: JSON.stringify({ text: choiceText })
    });
};

export const updateChoice = async (storyId: number, actId: number, choiceId: number, data: UpdateChoiceDto): Promise<void> => {
    const url = `${API_URL}/api/stories/${storyId}/acts/${actId}/choices/${choiceId}`;
    return apiFetch(url, {
        method: 'PATCH',
        headers: getAuthHeaders(),
        body: JSON.stringify(data)
    });
};

export const deleteChoice = async (storyId: number, actId: number, choiceId: number): Promise<void> => {
    const url = `${API_URL}/api/stories/${storyId}/acts/${actId}/choices/${choiceId}`;
    return apiFetch(url, {
        method: 'DELETE',
        headers: getAuthHeaders(),
    });
};