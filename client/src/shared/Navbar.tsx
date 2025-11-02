import { NavLink } from "react-router-dom"

const Navbar = () => {
    return (
        <header className="sticky-top">
            <nav className="navbar navbar-expand-md navbar-dark header-retro" role="navigation">
                <div className="container-fluid">
                    <a className="navbar-brand d-flex align-items-center" asp-area="" asp-controller="Home" asp-action="Index">
                        <img src="/img/pixel-avatar.svg" alt="logo" width="32" height="32" className="me-2 rounded" />
                        <span className="navbar-brand-text">StoryGame</span>
                    </a>
                    <button className="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#mainNavbar" aria-controls="mainNavbar"
                            aria-expanded="false" aria-label="Toggle navigation">
                        <span className="navbar-toggler-icon"></span>
                    </button>

                    <div className="collapse navbar-collapse" id="mainNavbar">
                        <ul className="navbar-nav me-auto mb-2 mb-md-0">
                            <li className="nav-item">
                                <NavLink
                                to="/"
                                className={({ isActive }) => "nav-link" + (isActive ? " active" : "")}
                                >
                                    <i className="bi bi-house-door-fill me-1" aria-hidden="true"></i>
                                    Home
                                </NavLink>
                            </li>

                            <li className="nav-item">
                                <NavLink
                                to="/build"
                                className={({ isActive }) => "nav-link" + (isActive ? " active" : "")}
                                >
                                    <i className="bi bi-hand-index-fill me-1" aria-hidden="true"></i>
                                    Build
                                </NavLink>
                            </li>

                            <li className="nav-item">
                                <NavLink
                                to="/game"
                                className={({ isActive }) => "nav-link" + (isActive ? " active" : "")}
                                >
                                    <i className="bi bi-play-circle-fill me-1" aria-hidden="true"></i>
                                    Play
                                </NavLink>
                            </li>
                        </ul>
                    </div>
                </div>
            </nav>
        </header>
    );
    // TODO: Add React Context to replace @section NavbarContent from Razor view
    // @await RenderSectionAsync("NavbarContent", required: false)
}

export default Navbar;