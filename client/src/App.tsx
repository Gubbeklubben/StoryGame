import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom'
import Home from './home/Home';

//import React from 'react';
import './App.css'

function App() {
  return (
    <>
        { /* Skip link for keyboard users */ }
        <a href="#active-content-anchor" className="skip-link" style={{
                position: 'absolute',
                left: '-999px',
                top: 'auto',
                padding: '8px',
                background: '#fff',
                color: '#000',
                zIndex: '100'
            }}>Skip to content</a>
        <header className="sticky-top">
            <nav className="navbar navbar-expand-md navbar-dark header-retro" role="navigation">
                <div className="container-fluid">
                    <a className="navbar-brand d-flex align-items-center" asp-area="" asp-controller="Home" asp-action="Index">
                        <img src="~/img/pixel-avatar.svg" alt="logo" width="32" height="32" className="me-2 rounded" />
                        <span className="navbar-brand-text">StoryGame</span>
                    </a>
                    <button className="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#mainNavbar" aria-controls="mainNavbar"
                            aria-expanded="false" aria-label="Toggle navigation">
                        <span className="navbar-toggler-icon"></span>
                    </button>

                    <div className="collapse navbar-collapse" id="mainNavbar">
                        <ul className="navbar-nav me-auto mb-2 mb-md-0">
                            { /*
                            @{ 
                                var controller = (ViewContext.RouteData.Values["controller"] ?? "").ToString();
                                var action = (ViewContext.RouteData.Values["action"] ?? "").ToString();

                                // Helper: IsActive(controller, action?)
                                // If action is null or empty, match controller only (controller-wide active).
                                bool IsActive(string? c, string? a)
                                {
                                    if (string.IsNullOrEmpty(c))
                                    {
                                        return false;
                                    }

                                    var sameController = string.Equals(controller, c, StringComparison.OrdinalIgnoreCase);
                                    if (string.IsNullOrEmpty(a))
                                    {
                                        return sameController;
                                    }

                                    return sameController && string.Equals(action, a, StringComparison.OrdinalIgnoreCase);
                                }
                            }*/ }

                            <li className="nav-item">
                                { /*@{ var homeActive = IsActive("Home", "Index"); } */ }
                                { /*<a className="nav-link @(homeActive ? "active" : "")" asp-area="" asp-controller="Home" asp-action="Index" aria-current="@(homeActive ? "page" : null)"><i className="bi bi-house-door-fill me-1" aria-hidden="true"></i>Home</a> */}
                            </li>

                            <li className="nav-item">
                                { /*
                                @{ var buildActive = IsActive("Build", null); }
                                <a className="nav-link @(buildActive ? "active" : "")" asp-area="" asp-controller="Build" asp-action="Index" aria-current="@(buildActive ? "page" : null)"><i className="bi bi-hand-index-fill me-1" aria-hidden="true"></i>Build</a>
                                */ }
                            </li>

                            <li className="nav-item">
                                { /*
                                @{ var playActive = IsActive("Game", null); }
                                <a className="nav-link @(playActive ? "active" : "")" asp-area="" asp-controller="Game" asp-action="StoryList" aria-current="@(playActive ? "page" : null)"><i className="bi bi-play-circle-fill me-1" aria-hidden="true"></i>Play</a>
                                */ }
                            </li>
                        </ul>
                        { /* @await RenderSectionAsync("NavbarContent", required: false) */ }
                    </div>
                </div>
            </nav>
        </header>
        <div className="container-fluid mt-2">
            <div className="row">
                { /*
                @if (IsSectionDefined("Sidebar"))
                {
                    <nav className="col-md-4 col-lg-3 sidebar">
                        @await RenderSectionAsync("Sidebar", required: false)
                    </nav>
                    <main className="col-md-8 col-lg-9 px-4">
                        @RenderBody()
                    </main>
                }
                else
                {
                    <main className="col-12 px-4">
                        @RenderBody()
                    </main>
                }
                    */}
                <Router>
                    <Routes>
                        <Route path="/" element={<Home />} />
                        {/*<Route path="/game" element={<Game />} />*/}
                        {/*<Route path="/build" element={<Build />} />*/}
                    </Routes>
                </Router>
            </div>
        </div>

        <footer className="border-top footer text-muted">
        </footer>
        { /*@await Html.PartialAsync("_Loader") */ }
        <script src="~/lib/jquery/dist/jquery.min.js"></script>
        <script src="~/lib/bootstrap/dist/js/bootstrap.bundle.min.js"></script>
        <script src="~/js/site.js" asp-append-version="true"></script>
        { /*@await RenderSectionAsync("Scripts", required: false)*/ }
    </>
  )
}

export default App
