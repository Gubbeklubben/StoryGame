import React, { useRef } from 'react';
import type { ActFullDto, UpdateActDto, UpdateChoiceDto } from '@/api';
import type { NonNullPartial } from '@/types/utils';
import ChoiceListEditor from '../components/ChoiceListEditor';

interface ActEditorViewProps {
    act: ActFullDto;
    onUpdateAct: (patch: NonNullPartial<UpdateActDto>) => void;
    onDeleteAct: () => void;
    onAddChoice: () => void;
    onUpdateChoice: (choiceId: number, patch: NonNullPartial<UpdateChoiceDto>) => void;
    onDeleteChoice: (choiceId: number) => void;
    onUploadImage: (file: File) => void;
}

const API_URL = import.meta.env.VITE_API_URL;

const ActEditorView: React.FC<ActEditorViewProps> = ({
    act,
    onUpdateAct,
    onDeleteAct,
    onAddChoice,
    onUpdateChoice,
    onDeleteChoice,
    onUploadImage,
}) => {
    
    const fileInputRef = useRef<HTMLInputElement>(null);

    const onFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        if (e.target.files && e.target.files.length > 0) {
            onUploadImage(e.target.files[0]);
        }
        // Optional: Reset value so you can select the same file again if needed
        e.target.value = '';
    };

    const handleUploadClick = () => {
        fileInputRef.current?.click();
    };

    return <>
        <div className="d-flex justify-content-between align-items-center">
            <h1 className="h3">Editing Act</h1>
            <button type="button" className="btn btn-sm btn-danger" onClick={onDeleteAct}>
                Delete Act
            </button>
        </div>

        <div className="d-grid gap-3">
            <div className="p-3 border rounded d-grid gap-2">
                <div>
                    <label>Title</label>
                    <input
                        value={act.title}
                        onChange={(e) => onUpdateAct({ title: e.target.value })}
                        className="form-control"
                    />
                </div>
                <div>
                    <label>Description</label>
                    <textarea
                        value={act.description ?? ''}
                        onChange={(e) => onUpdateAct({ description: e.target.value })}
                        className="form-control"
                    />
                </div>
                
                <div>
                    <label className="form-label">Act Image</label>
                        
                        <div className="d-flex flex-column gap-2">
                            {/* The Hidden Input */}
                            <input 
                                type="file" 
                                accept="image/*"
                                ref={fileInputRef}
                                style={{ display: 'none' }} // Completely hides the Norwegian text
                                onChange={onFileChange}
                            />

                            {/* The Visible Custom Button */}
                            <div>
                                <button 
                                    type="button" 
                                    className="btn btn-secondary"
                                    onClick={handleUploadClick}
                                >
                                    {/* Icons are nice here, e.g., <i className="bi bi-upload"></i> */}
                                    Upload Image
                                </button>
                            </div>

                        {act.imagePath && (
                            <div className="mt-2">
                                <img 
                                    src={`${API_URL}/${act.imagePath.replace(/^\//, '')}`}
                                    alt={act.title} 
                                    className="img-thumbnail"
                                    style={{ 
                                        maxHeight: '200px', 
                                        width: 'auto',
                                        objectFit: 'contain' 
                                    }}
                                />
                            </div>
                        )}
                    </div>
                </div>
            </div>

            <ChoiceListEditor
                act={act}
                onAddChoice={onAddChoice}
                onUpdateChoice={onUpdateChoice}
                onDeleteChoice={onDeleteChoice}
            />
        </div>
    </>;
};

export default ActEditorView;