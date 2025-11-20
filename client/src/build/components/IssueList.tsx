import { Link } from "react-router-dom";

export interface Issue {
    url?: string;
    title: string;
    description: string;
    context: string;
}

interface IssueListProps {
    title: string;
    description: string;
    issues: Issue[];
    color: 'danger' | 'warning'; // Bootstrap colors, could add more like 'info' or 'success' if desired
}

const IssueList: React.FC<IssueListProps> = ({ title, description, issues, color }) => {
    if (!issues.length) return;
    const icon = (color === 'danger' ? 'bi-x-circle' : 'bi-exclamation-triangle');
    return (
        <div className="mb-4">
            <h3 className={`text-${color}`}>
                <i className={`bi ${icon} me-2 lh-1`}></i>
                {title} ({issues.length})
            </h3>
            <p className="text-light mb-3">
                {description}
            </p>
            {issues.map((issue, index) => (
                <div key={index} className={`card mb-2 border-${color}`}>
                    <div className="card-body">
                        <h5 className={`card-title text-${color}`}>
                            {issue.title}
                        </h5>
                        <p className="card-text">{issue.description}</p>
                        {issue.context && (
                            <div className="text-muted small mb-2">
                                <strong>Location:</strong> {issue.context}
                            </div>
                        )}
                        {issue.url && (
                            <Link
                                to={issue.url}
                                className={`btn btn-sm btn-${color}`}
                            >
                                <i className="bi bi-arrow-right me-2 lh-1"></i>
                                Go to Act
                            </Link>
                        )}
                    </div>
                </div>
            ))}
        </div>
    );
}

export default IssueList;