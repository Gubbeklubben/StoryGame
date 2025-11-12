/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { Expression } from './Expression';
import type { Statement } from './Statement';
export type IfElseStatement = {
    condition?: Expression;
    ifBranch?: Array<Statement> | null;
    elseBranch?: Array<Statement> | null;
};

