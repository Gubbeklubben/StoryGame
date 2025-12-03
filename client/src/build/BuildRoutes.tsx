import { Routes, Route } from 'react-router-dom';
import StorySettingsEditor from './pages/StorySettingsEditor';
import ActEditor from './pages/ActEditor';
import BuildIndex from './pages/BuildIndex';
import StoryValidation from './pages/StoryValidation';
import PageNotFound from '../shared/PageNotFound';
import StoryEditorLayout from './layouts/StoryEditorLayout';

const BuildRoutes = () => {
    return (
        <Routes>
            {/* Index route - shows list of all stories with "New Story" button */}
            <Route index element={<BuildIndex />} />
            
            {/* Edit routes with sidebar */}
            <Route path="stories/:storyId" element={<StoryEditorLayout />}>
                <Route index element={<StorySettingsEditor />} />
                <Route path="acts/:actId" element={<ActEditor />} />
            </Route>
            
            {/* Validation route - standalone page without sidebar */}
            <Route path="stories/:storyId/validate" element={<StoryValidation />} />
            
            <Route path="*" element={<PageNotFound />} />
        </Routes>
    );
};

export default BuildRoutes;