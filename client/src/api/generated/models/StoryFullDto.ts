/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { StoryActMinimalDto } from './StoryActMinimalDto';
export type StoryFullDto = {
    storyId: number;
    title: string;
    description?: string | null;
    storyActs: Array<StoryActMinimalDto>;
    rootStoryActId?: number | null;
};

