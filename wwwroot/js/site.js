
// Gamified interactive behaviors for StoryGame
function initSite() {
	// Prevent double submits and add click animations
	document.querySelectorAll('.choice-form').forEach(function (form) {
		const btn = form.querySelector('button[type="submit"]');
		form.addEventListener('submit', function (e) {
			if (btn.disabled) {
				e.preventDefault();
				return;
			}
			// visual feedback
			btn.classList.add('pulse');
			btn.disabled = true;
			// show loader when navigating/submitting
			try { if (typeof showLoader === 'function') showLoader(); } catch (e) {}
			// small delay so the pulse is visible before navigation
			setTimeout(() => btn.classList.remove('pulse'), 700);
		});
	});

	// Keyboard shortcuts: number keys select choices (1..9)
	window.addEventListener('keydown', function (e) {
		// Ignore when focus is on input elements
		const active = document.activeElement;
		const tag = active && active.tagName;
		if (tag === 'INPUT' || tag === 'TEXTAREA' || (active && active.isContentEditable)) return;

		const key = e.key;
		if (/^[1-9]$/.test(key)) {
			const idx = parseInt(key, 10) - 1;
			const choices = Array.from(document.querySelectorAll('.choice-btn'));
			if (idx >= 0 && idx < choices.length) {
				// click the button associated with the index
				choices[idx].click();
			}
		}
	});

	// Toggle fallback body class when a .story-card is present (for browsers without :has())
	// This is meant to pin the story card on very small screens so the outer page doesn't scroll,
	// keeping the story card fixed in the viewport and letting its internal .card-body scroll
	function updateStoryCardActive() {
		try {
			const hasStoryCard = document.querySelector('.story-card') !== null;
			if (hasStoryCard) document.body.classList.add('story-card-active');
			else document.body.classList.remove('story-card-active');
		} catch (e) { /* ignore */ }
	}

	/* ---------- Smooth scroll ---------- */
	// Smooth scroll helper using requestAnimationFrame for consistent duration
	function smoothScrollToElement(el, durationMs) {
		if (!el) return;
		const start = window.scrollY || window.pageYOffset;
		const rect = el.getBoundingClientRect();
		let target = rect.top + start;

		// Apply scroll-margin-top if set via CSS
		const computed = window.getComputedStyle(el);
		let marginTop = 0;
		try { marginTop = parseInt(computed.scrollMarginTop || 0, 10) || 0; } catch (e) { marginTop = 0; }
		target -= marginTop;

		const distance = target - start;
		// default to a slightly shorter smooth duration (700ms) for snappier feel
		const duration = Math.max(150, durationMs || 700);
		let startTime = null;

		function easeInOutCubic(t) {
			return t < 0.5 ? 4 * t * t * t : 1 - Math.pow(-2 * t + 2, 3) / 2;
		}

		function step(ts) {
			if (startTime === null) startTime = ts;
			const elapsed = ts - startTime;
			const progress = Math.min(1, elapsed / duration);
			const eased = easeInOutCubic(progress);
			window.scrollTo(0, Math.round(start + distance * eased));
			if (elapsed < duration) window.requestAnimationFrame(step);
		}

		window.requestAnimationFrame(step);
	}

	// Scroll to Play content (smoother duration)
	function scrollToActiveContent() {
		const el = document.getElementById('active-content-anchor');
		if (!el) return;
		// small delay to let layout and images settle; kept short for responsiveness
		setTimeout(() => smoothScrollToElement(el, 700), 50);
	}

	// Run on initial load (we're already inside DOMContentLoaded handler)
	updateStoryCardActive();

	// If an active content anchor is present, scroll to it.
	if (document.getElementById('active-content-anchor')) {
		scrollToActiveContent();
		// Retry after layout/images settle on slower devices
		setTimeout(scrollToActiveContent, 250);
		// Also attempt after full load (images/fonts)
		window.addEventListener('load', () => setTimeout(scrollToActiveContent, 80));
	}

		/* ---------- Loader utility ---------- */
	function _ensureLoader() {
		// Create loader container only if missing. Visuals/animation are handled in CSS.
		const existing = document.getElementById('sg-loader-overlay');
		if (existing) return existing;
		const div = document.createElement('div');
		div.id = 'sg-loader-overlay';
		// accessibility: hidden by default
		div.setAttribute('role', 'status');
		div.setAttribute('aria-live', 'polite');
		div.setAttribute('aria-hidden', 'true');

		// Use the CSS spinner markup for better performance and theming
		const spinner = document.createElement('div');
		spinner.className = 'sg-spinner';
		spinner.setAttribute('aria-hidden', 'true');

		// Accessible sr-only text for screen readers
		const sr = document.createElement('div');
		sr.className = 'sr-only';
		sr.textContent = 'Loading';

		div.appendChild(spinner);
		div.appendChild(sr);

		document.body.appendChild(div);
		return div;
	}

	function showLoader() {
		try {
			const l = _ensureLoader();
			// Make visible via CSS class and update ARIA
			l.classList.add('show');
			l.setAttribute('aria-hidden', 'false');
		} catch (e) { /* ignore */ }
	}

	function hideLoader() {
		try {
			const l = document.getElementById('sg-loader-overlay');
			if (!l) return;
			// Hide visually via CSS and update ARIA
			l.classList.remove('show');
			l.setAttribute('aria-hidden', 'true');
		} catch (e) { /* ignore */ }
	}

	/* ---------- Global click/submit loader hooks ---------- */
	// Delegate clicks on links to show loader for internal navigations
	document.addEventListener('click', function (e) {
		try {
			let el = e.target;
			// Walk up to an anchor if necessary
			while (el && el.tagName !== 'A') el = el.parentElement;
			if (!el || el.tagName !== 'A') return;
			// Respect opt-out
			if (el.classList.contains('no-loader') || el.dataset.noLoader !== undefined) return;
			// Ignore external links, mailto, tel, anchors, targets, and modified clicks
			const href = el.getAttribute('href');
			if (!href || href.startsWith('#') || href.startsWith('mailto:') || href.startsWith('tel:')) return;
			if (el.target && el.target !== '' && el.target !== '_self') return;
			if (e.metaKey || e.ctrlKey || e.shiftKey || e.altKey) return;
			// Same-origin check
			try {
				const u = new URL(el.href, window.location.href);
				if (u.origin !== window.location.origin) return;
			} catch (err) { return; }
			// Show loader (will be hidden on load or when AJAX completes)
			try { showLoader(); } catch (err) {}
		} catch (err) { /* ignore */ }
	}, true);

	// Show loader on form submit unless opted-out
	document.addEventListener('submit', function (e) {
		try {
			const frm = e.target;
			if (!(frm && frm.tagName === 'FORM')) return;
			if (frm.classList.contains('no-loader') || frm.dataset.noLoader !== undefined) return;
			try { showLoader(); } catch (err) {}
		} catch (err) { /* ignore */ }
	}, true);

	// Ensure loader is hidden after full load
	window.addEventListener('load', () => {
		try { hideLoader(); } catch (e) { /* ignore */ }
	});
}

if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', initSite);
} else {
    // Document already parsed
    initSite();
}
