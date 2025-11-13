import { createContext, useContext } from 'react';
import type { StoryActMinimal } from '../types';


export interface BuildContextType {
    storyActs: StoryActMinimal[];
}


export const BuildContext = createContext<BuildContextType | null>(null);


export const useBuildContext = () => {
    const context = useContext(BuildContext);
    if (context === null) {
        throw new Error('useBuildContext must be used within a BuildContext.Provider');
    }
    return context;
};