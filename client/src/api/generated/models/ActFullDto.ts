/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { ChoiceDto } from './ChoiceDto';
export type ActFullDto = {
    storyId: number;
    actId: number;
    title: string;
    description?: string;
    imagePath?: string;
    choices: Array<ChoiceDto>;
};

