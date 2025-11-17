/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { ErrorType } from './ErrorType';
export type Error = {
    errorType: ErrorType;
    errorMessage: string;
    storyActId?: number | null;
    choiceId?: number | null;
    stmtIndex?: number | null;
    path?: Array<number> | null;
};

