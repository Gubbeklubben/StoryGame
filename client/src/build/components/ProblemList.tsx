import {Link} from "react-router-dom";
import React from "react";

export interface ProblemProps {
    url?: string;
    title: string;
    description: string;
}

interface ProblemListProps {
    title: string;
    description: string;
    problems: ProblemProps[];
    color: 'danger' | 'warning'; // Bootstrap colors, could add more like 'info' or 'success' if desired
}

const ProblemList: React.FC<ProblemListProps> = ({ title, description, problems, color }) => {
    if (!problems.length) return;
    const icon = (color === 'danger' ? 'bi-exclamation-circle' : 'bi-exclamation-triangle');
    return (
        <div className="mb-4">
            <h2 className={`text-${color}`}>
                <i className={`bi ${icon} me-2 lh-1`}></i>
                {title} ({problems.length})
            </h2>
            <p className="text-light mb-3">
                {description}
            </p>
            {problems.map((problem, index) => (
                <div key={index} className={`card mb-2 border-${color}`}>
                    <div className="card-body">
                        <h3 className={`card-title text-${color}`}>
                            {problem.title}
                        </h3>
                        <p className="card-text">{problem.description}</p>
                        {problem.url && (
                            <Link
                                to={problem.url}
                                className={`btn btn-sm btn-${color}`}
                            >
                                <i className="bi bi-arrow-right me-2 lh-1"></i>
                                Edit act
                            </Link>
                        )}
                    </div>
                </div>
            ))}
        </div>
    );
}

export default ProblemList;