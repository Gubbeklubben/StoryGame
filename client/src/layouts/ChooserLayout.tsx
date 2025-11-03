import { Outlet, useMatch } from 'react-router-dom';
import ChooserCards from '../shared/ChooserCards';

const ChooserLayout = () => {
    // useMatch with `end: true` ensures exact-route matching.
    const isRoot = !!useMatch({ path: '/', end: true });
    const isGameIndex = !!useMatch({ path: '/game', end: true });

    const showChooser = isRoot || isGameIndex;

    return (
        <>
            {showChooser && (
                <div className="container">
                    <ChooserCards />
                </div>
            )}
            <Outlet />
        </>
    );
};

export default ChooserLayout;
