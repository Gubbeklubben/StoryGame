/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { Statement } from './Statement';
import type { Variable } from './Variable';
export type IfElse = {
    condition: Variable;
    ifBranch: Array<Statement>;
    elseBranch: Array<Statement>;
    readonly statementType: 'IfElse';
};

