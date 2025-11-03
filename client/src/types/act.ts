export interface Choice {
    text: string;
}

export interface Act {
    title: string;
    description: string;
    imagePath: string | null;
    choices: Choice[];
}