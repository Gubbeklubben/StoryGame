export interface Variable {
    expr_type: 'literal' | 'variable';
    value: boolean;
}

export interface AssignVariableStatement {
    id: number;
    StatementType: 'AssignVariable';
    name: string;
    value: Variable;
}

export interface GotoStoryActStatement {
    id: number;
    StatementType: 'GotoStoryAct';
    targetStoryActId: number;
}

export interface IfElseStatement {
    id: number;
    StatementType: 'IfElse';
    condition: Variable;
    ifBranch: Statement[];
    elseBranch: Statement[];
}

// Union Type for all Statements
export type Statement = 
    | AssignVariableStatement
    | GotoStoryActStatement
    | IfElseStatement;

export interface EditChoice {
    choiceId: number;
    text: string;
    statements: Statement[];
}

export interface StoryActFull {
    storyId: number;
    storyActId: number;
    title: string;
    description: string;
    imagePath: string | null;
    choices: EditChoice[];
}

export interface UpdateStoryDto {
    title?: string;
    description?: string | null;
}

export interface CreateStoryDto {
    title: string;
    description?: string | null;
}