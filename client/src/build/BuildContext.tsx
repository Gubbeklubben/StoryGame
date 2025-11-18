import { createContext, useContext, useEffect, useState } from 'react';
import type { CreateStoryActDto, StoryActMinimalDto } from '@/api';
import { addStoryAct, deleteStoryAct, getAllStoryActs } from './BuildService';

interface BuildContextType {
    storyActs: StoryActMinimalDto[];
    onAddStoryAct: (act: CreateStoryActDto) => Promise<StoryActMinimalDto>;
    onDeleteStoryAct: (storyActId: number) => Promise<void>;
    loading: boolean;
    error: string | null;
}

const BuildContext = createContext<BuildContextType | null>(null);

interface BuildProviderProps {
    storyId: number;
    children: React.ReactNode;
}

export const BuildContextProvider: React.FC<BuildProviderProps> = ({ storyId, children }) => {
    const [storyActs, setStoryActs] = useState<StoryActMinimalDto[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    const fetchData = async () => {
        try {
            setLoading(true);
            const data = await getAllStoryActs(storyId);
            setStoryActs(data);
        } catch (err) {
            console.error(err);
            setError(`Failed to load acts: ${err instanceof Error ? err.message : String(err)}`);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchData();
    }, [storyId]);

    const onAddStoryAct = async (act: CreateStoryActDto) => {
        const newAct = await addStoryAct(storyId, act);
        // Add the new act to the end of the list
        setStoryActs(prev => [...prev, newAct]);
        return newAct;
    };

    const onDeleteStoryAct = async (storyActId: number) => {
        await deleteStoryAct(storyId, storyActId);
        setStoryActs(prev => prev.filter(a => a.storyActId !== storyActId));
    };

    return (
        <BuildContext.Provider value={{ storyActs, onAddStoryAct, onDeleteStoryAct, loading, error }}>
            {children}
        </BuildContext.Provider>
    );
};

export const useBuildContext = () => {
    const context = useContext(BuildContext);
    if (context === null) {
        throw new Error('useBuildContext must be used within a BuildContext.Provider');
    }
    return context;
};