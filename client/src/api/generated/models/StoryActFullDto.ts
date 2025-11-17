/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { ChoiceDto } from './ChoiceDto';
export type StoryActFullDto = {
    storyId: number;
    storyActId: number;
    title: string;
    description?: string | null;
    imagePath?: string | null;
    choices: Array<ChoiceDto>;
};

