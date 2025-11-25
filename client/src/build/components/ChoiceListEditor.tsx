import type { ActFullDto, UpdateChoiceDto } from "@/api"
import ChoiceEditor from "./ChoiceEditor";
import type { NonNullPartial } from "@/types/utils";
import React from "react";

interface ChoiceListEditorLayoutProps {
    act: ActFullDto;
    onAddChoice: () => void;
    onUpdateChoice: (choiceId: number, patch: NonNullPartial<UpdateChoiceDto>) => void;
    onDeleteChoice: (choiceId: number) => void;
}

const ChoiceListEditor: React.FC<ChoiceListEditorLayoutProps> = ({
    act,
    onAddChoice,
    onUpdateChoice,
    onDeleteChoice,
}) => {
    return <>
        <div>
            <h4>Choices</h4>
            <div className="d-grid gap-2">
                {act.choices && act.choices.length > 0 ? (
                    act.choices.map(choice => (
                        <ChoiceEditor
                            key={choice.choiceId}
                            choice={choice}
                            onUpdate={patch => onUpdateChoice(choice.choiceId, patch)}
                            onDelete={() => onDeleteChoice(choice.choiceId)}
                        />
                    ))
                ) : (
                    <p className="text-secondary">No choices added. This act will be treated as an ending.</p>
                )}
                <div>
                    <button type="button" className="btn btn-primary" onClick={onAddChoice}>
                        Add New Choice
                    </button>
                </div>
            </div>
        </div>
    </>
};

export default ChoiceListEditor;