// Basert på dine C# DTO-er og Razor-filer
export interface AssignVariableStatement {
    id: number;
    type: 'AssignVariable';
    variableName: string;
    variableValue: 'true' | 'false';
}

export interface GotoStoryActStatement {
    id: number;
    type: 'GotoStoryAct';
    targetStoryActId: number;
}

export interface IfElseStatement {
    id: number;
    type: 'IfElse';
    conditionVariable: string;
    ifBranch: Statement[];
    elseBranch: Statement[];
}

// Union Type for alle Statements
export type Statement = 
    | AssignVariableStatement
    | GotoStoryActStatement
    | IfElseStatement;

/**
 * Tilsvarer C# 'ChoiceDto' (DTO/Response/ChoiceDto.cs)
 */
export interface EditChoice {
    choiceId: number;
    text: string;
    statements: Statement[];
}

/**
 * Tilsvarer C# 'StoryActFullDto' (DTO/Response/StoryActFullDto.cs)
 */
export interface StoryActFull {
    storyId: number;
    storyActId: number;
    title: string;
    description: string;
    imagePath: string | null;
    choices: EditChoice[];
}

// --- HER ER DEN MANGLENDE TYPEN ---
/**
 * Tilsvarer dataene som BuildService.updateStory forventer.
 * Basert på C# UpdateStoryDto.cs
 */
export interface UpdateStoryDto {
    title?: string;
    description?: string | null;
}