// --- STATEMENT TYPES ---
// (Based on your Razor files)

export interface AssignVariableStatement {
    id: number; // Added 'id' to each sub-type
    type: 'AssignVariable';
    variableName: string;
    variableValue: 'true' | 'false';
}

export interface GotoStoryActStatement {
    id: number; // Added 'id' to each sub-type
    type: 'GotoStoryAct';
    targetStoryActId: number;
}

export interface IfElseStatement {
    id: number; // Added 'id' to each sub-type
    type: 'IfElse';
    conditionVariable: string;
    ifBranch: Statement[]; // Recursive type
    elseBranch: Statement[];
}

/**
 * A 'Union Type' for all possible Statements.
 * This is a clean discriminated union.
 */
export type Statement = 
    | AssignVariableStatement
    | GotoStoryActStatement
    | IfElseStatement;


// --- MAIN TYPES ---
// (Based on your C# DTOs)

/**
 * Corresponds to your C# 'ChoiceDto' (DTO/Response/ChoiceDto.cs)
 */
export interface EditChoice {
    choiceId: number;
    text: string;
    statements: Statement[];
}

/**
 * Corresponds to your C# 'StoryActFullDto' (DTO/Response/StoryActFullDto.cs)
 */
export interface StoryActFull {
    storyId: number;
    storyActId: number;
    title: string;
    description: string;
    imagePath: string | null;
    choices: EditChoice[];
}