import { Outlet, useParams } from "react-router-dom";
import StoryDetailsList from "../components/StoryDetailsList";
import { BuildContextProvider } from "../BuildContext";

// Layout with sidebar for story editing pages
// TODO: Use context to update list of story acts everywhere at once
const StoryEditorLayout = () => {
    const params = useParams();
    const storyId = Number(params.storyId);
    const storyActId = Number(params.storyActId);

    return (
        <BuildContextProvider storyId={storyId}>
            <div className="container-fluid mt-3">
                <div className="row">
                    <aside className="col-md-3 mb-3">
                        <StoryDetailsList storyId={storyId} activeStoryActId={storyActId} />
                    </aside>
                    <div className="col-md-9">
                        <Outlet />
                    </div>
                </div>
            </div>
        </BuildContextProvider>
    );
};

export default StoryEditorLayout;