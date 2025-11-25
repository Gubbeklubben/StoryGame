import { createContext, useContext, useEffect, useState } from 'react';
import type { CreateActDto, ActMinimalDto } from '@/api';
import { addAct, deleteAct, getAllActs } from './BuildService';

interface BuildContextType {
    acts: ActMinimalDto[];
    onAddAct: (act: CreateActDto) => Promise<ActMinimalDto>;
    onUpdateAct: (act: ActMinimalDto) => Promise<void>;
    onDeleteAct: (actId: number) => Promise<void>;
    loading: boolean;
    error: string | null;
}

const BuildContext = createContext<BuildContextType | null>(null);

interface BuildProviderProps {
    storyId: number;
    children: React.ReactNode;
}

export const BuildContextProvider: React.FC<BuildProviderProps> = ({ storyId, children }) => {
    const [acts, setActs] = useState<ActMinimalDto[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    const fetchData = async () => {
        setLoading(true);
        setError(null);
        try {
            const data = await getAllActs(storyId);
            setActs(data);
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

    const onAddAct = async (act: CreateActDto) => {
        const newAct = await addAct(storyId, act);
        // Add the new act to the end of the list
        setActs(prev => [...prev, newAct]);
        return newAct;
    };

    const onUpdateAct = async (updatedAct: ActMinimalDto) => {
        setActs(prev => prev.map(act =>
            act.actId === updatedAct.actId ? updatedAct : act
        ));
    }

    const onDeleteAct = async (actId: number) => {
        await deleteAct(storyId, actId);
        setActs(prev => prev.filter(a => a.actId !== actId));
    };

    return (
        <BuildContext.Provider value={{ acts, onAddAct, onUpdateAct, onDeleteAct, loading, error }}>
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