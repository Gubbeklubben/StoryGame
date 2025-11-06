// Types for story building/editing

export interface StoryActMinimal { // Will move to act.ts eventually, but keeping here for now due to its primary use as a nested property of story data
    storyActId: number;
    title: string;
}

export interface StoryFull {
    storyId: number;
    title: string;
    description: string | null;
    storyActs: StoryActMinimal[];
    rootStoryActId: number | null;
}

export interface StoryMinimal {
    storyId: number;
    title: string;
}
