import React from 'react';

interface LoaderProps {
	visible: boolean,
	message: string,
}

const Loader: React.FC<LoaderProps> = ({ visible = true, message = 'Loading' }) => {
	if (!visible) return null;

	return (
		<div id="sg-loader-overlay" role="status" aria-live="polite">
			{/* spinner is decorative */}
			<div className="sg-spinner" aria-hidden="true">
				<div className="flame-core" aria-hidden="true"></div>
			</div>
			<span className="sr-only">{message}</span>
		</div>
	);
};

export default React.memo(Loader);