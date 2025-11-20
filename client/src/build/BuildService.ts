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
    UpdateStoryDto,
    UploadedImageDto,
    StaticAnalysisResultDto
} from '@/api';
import apiFetch from '../utils/apiFetch';

const API_URL = import.meta.env.VITE_API_URL || '';

export const createStory = async (data: CreateStoryDto): Promise<StoryMinimalDto> => {
    return await apiFetch<StoryMinimalDto>(
        `${API_URL}/api/stories`,
        {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(data)
        });
}

export const getStory = async (storyId: number): Promise<StoryFullDto> => {
    return await apiFetch<StoryFullDto>(
        `${API_URL}/api/stories/${storyId}`,
        {
            method: 'GET',
        });
}

export const updateStory = async (storyId: number, data: UpdateStoryDto): Promise<void> => {
    await apiFetch(
        `${API_URL}/api/stories/${storyId}`,
        {
            method: 'PATCH',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(data)
        });
}

export const getStaticAnalysis = async (storyId: number): Promise<StaticAnalysisResultDto> => {
    return await apiFetch<StaticAnalysisResultDto>(
        `${API_URL}/api/stories/${storyId}/static-analysis`,
        {
            method: 'GET',
            headers: getAuthHeaders()
        });
}

export const deleteStory = async (storyId: number): Promise<void> => {
    await apiFetch(
        `${API_URL}/api/stories/${storyId}`,
        {
            method: 'DELETE',
        });
}

export const addAct = async (storyId: number, data: CreateActDto): Promise<ActMinimalDto> => {
    return await apiFetch<ActMinimalDto>(
        `${API_URL}/api/stories/${storyId}/acts`,
        {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(data)
        });
}

export const getAllActs = async (storyId: number): Promise<ActMinimalDto[]> => {
    return apiFetch<ActMinimalDto[]>(
        `${API_URL}/api/stories/${storyId}/acts`,
        {
            method: 'GET',
        });
};

export const getAct = async (storyId: number, actId: number): Promise<ActFullDto> => {
    return apiFetch<ActFullDto>(
        `${API_URL}/api/stories/${storyId}/acts/${actId}`,
        {
            method: 'GET',
        });
};

export const updateAct = async (storyId: number, actId: number, data: UpdateActDto): Promise<void> => {
    await apiFetch(
        `${API_URL}/api/stories/${storyId}/acts/${actId}`,
        {
            method: 'PATCH',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(data)
        });
};

export const deleteAct = async (storyId: number, actId: number): Promise<void> => {
    await apiFetch(
        `${API_URL}/api/stories/${storyId}/acts/${actId}`,
        {
            method: 'DELETE',
        });
};

export const addChoice = async (storyId: number, actId: number, choiceText: string): Promise<ChoiceDto> => {
    return apiFetch(
        `${API_URL}/api/stories/${storyId}/acts/${actId}/choices`,
        {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ text: choiceText })
        });
};

export const updateChoice = async (storyId: number, actId: number, choiceId: number, data: UpdateChoiceDto): Promise<void> => {
    return apiFetch(
        `${API_URL}/api/stories/${storyId}/acts/${actId}/choices/${choiceId}`,
        {
            method: 'PATCH',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(data)
        });
};

export const deleteChoice = async (storyId: number, actId: number, choiceId: number): Promise<void> => {
    return apiFetch(
        `${API_URL}/api/stories/${storyId}/acts/${actId}/choices/${choiceId}`,
        {
            method: 'DELETE',
        });
};

export const uploadActImage = async (storyId: number, actId: number, file: File): Promise<UploadedImageDto> => {
    const formData = new FormData();
    formData.append('file', file);
    return apiFetch<UploadedImageDto>(
        `${API_URL}/api/stories/${storyId}/acts/${actId}/image`,
        {
            method: 'PATCH',
            body: formData,
        });
};