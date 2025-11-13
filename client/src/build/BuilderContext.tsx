import { createContext, useContext } from 'react';
import type { StoryActMinimal } from '../types';


export interface BuilderContextType {
    storyActs: StoryActMinimal[];
}


export const BuilderContext = createContext<BuilderContextType | null>(null);


export const useBuilderContext = () => {
    const context = useContext(BuilderContext);
    if (context === null) {
        throw new Error('useBuilderContext must be used within a BuilderContext.Provider');
    }
    return context;
};