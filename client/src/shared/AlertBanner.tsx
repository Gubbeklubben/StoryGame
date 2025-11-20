interface AlertBannerVariantProps {
    message: string | string[];
}

interface AlertBannerProps extends AlertBannerVariantProps {
    variant?: "danger" | "success"; // These correspond to Bootstrap alert styles
}

const AlertBanner: React.FC<AlertBannerProps> = ({ message, variant }) => {
    const list = Array.isArray(message) ? message : [message];

    return (
        <div className={`alert alert-${variant} text-center`} role="alert" style={{ whiteSpace: 'pre-line' }}>
            {list.map((message, index) => (
                <div key={index}>{message}</div>
            ))}
        </div>
    );
};

export const ErrorBanner: React.FC<AlertBannerVariantProps> =
    ({message}) => <AlertBanner message={message} variant="danger" />
export const SuccessBanner: React.FC<AlertBannerVariantProps> =
    ({message}) => <AlertBanner message={message} variant="success" />
