interface Props {
    id?: string;
    visible: boolean;
    className?: string;
}

export default function PasswordHelp({ id = 'passwordHelp', visible, className }: Props) {
    return (
        <div
            id={id}
            className={className ?? 'form-text mt-1'}
            role="note"
            aria-hidden={!visible}
            style={{ display: visible ? undefined : 'none' }}
        >
            Passwords must include:
            <ul className="mb-0">
                <li>At least 6 characters</li>
                <li>One uppercase letter (A-Z)</li>
                <li>One lowercase letter (a-z)</li>
                <li>One digit (0-9)</li>
                <li>One non-alphanumeric character (e.g. !@#$%)</li>
            </ul>
        </div>
    );
}
