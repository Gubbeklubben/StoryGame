// Gamified interactive behaviors for StoryGame
function initSite() {
	document.querySelectorAll('.choice-form').forEach(function (form) {
		const btn = form.querySelector('button[type="submit"]');
		form.addEventListener('submit', function (e) {
			if (btn.disabled) {
				e.preventDefault();
				return;
			}
			btn.classList.add('pulse');
			btn.disabled = true;
			try { if (typeof showLoader === 'function') showLoader(); } catch (e) { }
			setTimeout(() => btn.classList.remove('pulse'), 700);
		});
	});

	// Keyboard shortcuts: 1-9 select choices
	window.addEventListener('keydown', function (e) {
		const active = document.activeElement;
		const tag = active && active.tagName;
		if (tag === 'INPUT' || tag === 'TEXTAREA' || (active && active.isContentEditable)) return;

		const key = e.key;
		if (/^[1-9]$/.test(key)) {
			const idx = parseInt(key, 10) - 1;
			const choices = Array.from(document.querySelectorAll('.choice-btn'));
			if (idx >= 0 && idx < choices.length) {
				choices[idx].click();
			}
		}
	});

	// Fallback for browsers without :has() support
	function updateStoryCardActive() {
		try {
			const selector = '.current-act-card, .story-card';
			const hasStoryCard = document.querySelector(selector) !== null;
			if (hasStoryCard) document.body.classList.add('story-card-active');
			else document.body.classList.remove('story-card-active');
		} catch (e) { /* ignore */ }
	}

	function smoothScrollToElement(el, durationMs) {
		if (!el) return;
		const start = window.scrollY || window.pageYOffset;
		const rect = el.getBoundingClientRect();
		let target = rect.top + start;

		const computed = window.getComputedStyle(el);
		let marginTop = 0;
		try { marginTop = parseInt(computed.scrollMarginTop || 0, 10) || 0; } catch (e) { marginTop = 0; }
		target -= marginTop;

		const distance = target - start;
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

	function scrollToActiveContent() {
		const el = document.getElementById('active-content-anchor');
		if (!el) return;
		setTimeout(() => smoothScrollToElement(el, 700), 50);
	}

	updateStoryCardActive();

	if (document.getElementById('active-content-anchor')) {
		scrollToActiveContent();
		setTimeout(scrollToActiveContent, 250);
		window.addEventListener('load', () => setTimeout(scrollToActiveContent, 80));
	}

	function _ensureLoader() {
		const existing = document.getElementById('sg-loader-overlay');
		if (existing) return existing;
		const div = document.createElement('div');
		div.id = 'sg-loader-overlay';
		div.setAttribute('role', 'status');
		div.setAttribute('aria-live', 'polite');
		div.setAttribute('aria-busy', 'false');

		const spinner = document.createElement('div');
		spinner.className = 'sg-spinner';
		spinner.setAttribute('aria-hidden', 'true');

		const flameCore = document.createElement('div');
		flameCore.className = 'flame-core';
		spinner.appendChild(flameCore);

		const sr = document.createElement('span');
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
			l.classList.add('show');
			l.setAttribute('aria-busy', 'true');
		} catch (e) { /* ignore */ }
	}

	function hideLoader() {
		try {
			const l = document.getElementById('sg-loader-overlay');
			if (!l) return;
			l.classList.remove('show');
			l.setAttribute('aria-busy', 'false');
		} catch (e) { /* ignore */ }
	}

	// Show loader on internal navigation clicks
	document.addEventListener('click', function (e) {
		try {
			let el = e.target;
			while (el && el.tagName !== 'A') el = el.parentElement;
			if (!el || el.tagName !== 'A') return;
			if (el.classList.contains('no-loader') || el.dataset.noLoader !== undefined) return;
			const href = el.getAttribute('href');
			if (!href || href.startsWith('#') || href.startsWith('mailto:') || href.startsWith('tel:')) return;
			if (el.target && el.target !== '' && el.target !== '_self') return;
			if (e.metaKey || e.ctrlKey || e.shiftKey || e.altKey) return;
			try {
				const u = new URL(el.href, window.location.href);
				if (u.origin !== window.location.origin) return;
			} catch (err) { return; }
			try { showLoader(); } catch (err) { }
		} catch (err) { /* ignore */ }
	}, true);

	document.addEventListener('submit', function (e) {
		try {
			const frm = e.target;
			if (!(frm && frm.tagName === 'FORM')) return;
			if (frm.classList.contains('no-loader') || frm.dataset.noLoader !== undefined) return;
			try { showLoader(); } catch (err) { }
		} catch (err) { /* ignore */ }
	}, true);

	window.addEventListener('load', () => {
		try { hideLoader(); } catch (e) { /* ignore */ }
	});

	// Also hide loader when page is loaded from bfcache
	// (This happens when using the back button in the browser)
	window.addEventListener('pageshow', () => {
		try { hideLoader(); } catch (e) { /* ignore */ }
	});
}

if (document.readyState === 'loading') {
	document.addEventListener('DOMContentLoaded', initSite);
} else {
	initSite();
}
