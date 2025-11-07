import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import StoryDetailsList from './StoryDetailsList';
import { fetchStoryFull, updateStory, deleteStory, setRootStoryAct } from './BuildService';
import type { StoryActMinimal, StoryFull } from '../types';

const EditStory = () => {
    const { storyId: storyIdParam } = useParams();
    const storyId = Number(storyIdParam);
    const navigate = useNavigate();

    const [story, setStory] = useState<StoryFull | null>(null);
    const [title, setTitle] = useState('');
    const [description, setDescription] = useState<string | null>('');
    const [rootStoryActId, setRootStoryActId] = useState<number | null>(null);
    const [saving, setSaving] = useState(false);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        let ignore = false;
        const load = async () => {
            try {
                setLoading(true);
                const data = await fetchStoryFull(storyId);
                if (ignore) return;
                setStory(data);
                setTitle(data.title);
                setDescription(data.description);
                setRootStoryActId(data.rootStoryActId ?? null);
            } catch (e) {
                setError(e instanceof Error ? e.message : 'Failed to load story');
            } finally {
                setLoading(false);
            }
        };
        if (!Number.isFinite(storyId)) {
            setError('Invalid story id');
            setLoading(false);
            return;
        }
        load();
        return () => { ignore = true; };
    }, [storyId]);

    const handleSave = async (e: React.FormEvent) => {
        e.preventDefault();
        try {
            setSaving(true);
            await updateStory(storyId, { title, description });
            // refetch minimal fields
            const data = await fetchStoryFull(storyId);
            setStory(data);
        } catch (e) {
            setError(e instanceof Error ? e.message : 'Failed to save story');
        } finally {
            setSaving(false);
        }
    };

    const handleDelete = async () => {
        if (!confirm('Are you sure you want to delete this Story? This action cannot be undone.')) return;
        try {
            await deleteStory(storyId);
            navigate('/build');
        } catch (e) {
            setError(e instanceof Error ? e.message : 'Failed to delete story');
        }
    };

    const handleRootChange = async (e: React.ChangeEvent<HTMLSelectElement>) => {
        const newRootId = Number(e.target.value);
        try {
            await setRootStoryAct(storyId, newRootId);
            setRootStoryActId(newRootId);
        } catch (e) {
            setError(e instanceof Error ? e.message : 'Failed to set root act');
        }
    };

    if (loading) {
        return <div className="container"><p className="text-muted">Loading story…</p></div>;
    }

    if (error) {
        return <div className="container"><div className="alert alert-danger">{error}</div></div>;
    }

    if (!story) return null;

    return (
        <div className="container-fluid">
            <div className="row">
                <aside className="col-md-3 mb-3">
                    <StoryDetailsList storyId={storyId} />
                </aside>
                <div className="col-md-9">
                    <div className="d-flex gap-3 align-items-center mb-3">
                        <h1 className="h3 mb-0">Story Settings</h1>
                        <button type="button" onClick={handleDelete} className="btn btn-sm btn-danger">Delete Story</button>
                    </div>

                    <form onSubmit={handleSave} className="mb-3">
                        <div className="d-grid gap-2">
                            <div>
                                <label className="form-label">Title</label>
                                <input
                                    value={title}
                                    onChange={e => setTitle(e.target.value)}
                                    className="form-control"
                                    required
                                />
                            </div>
                            <div>
                                <label className="form-label">Description</label>
                                <textarea
                                    value={description ?? ''}
                                    onChange={e => setDescription(e.target.value)}
                                    className="form-control"
                                    maxLength={2000}
                                />
                                <div className="form-text">Max 2000 characters.</div>
                            </div>
                            <div>
                                <button type="submit" className="btn btn-primary" disabled={saving}>{saving ? 'Saving…' : 'Save Changes'}</button>
                            </div>
                        </div>
                    </form>

                    <div className="mt-3">
                        <label className="form-label" htmlFor="rootSelect">Root Act</label>
                        {story.storyActs.length === 0 ? (
                            <select id="rootSelect" className="form-select" disabled>
                                <option>No acts yet</option>
                            </select>
                        ) : (
                            <select id="rootSelect" className="form-select" value={rootStoryActId ?? ''} onChange={handleRootChange}>
                                <option value="" disabled>Select root act…</option>
                                {story.storyActs.map((act: StoryActMinimal) => (
                                    <option key={act.storyActId} value={act.storyActId}>{act.title}</option>
                                ))}
                            </select>
                        )}
                        <div className="form-text">Select the starting act for this story.</div>
                    </div>
                </div>
            </div>
        </div>
    );
};

export default EditStory;
