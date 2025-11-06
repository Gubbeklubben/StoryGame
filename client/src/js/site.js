/**
 * Gamified interactive behaviors for StoryGame
 */

// Constants
const SELECTORS = {
	CHOICE_FORM: '.choice-form',
	CHOICE_BTN: '.choice-btn',
	SUBMIT_BTN: 'button[type="submit"]',
	STORY_CARD: '.current-act-card, .story-card',
	ACTIVE_CONTENT: 'active-content-anchor',
	LOADER: 'sg-loader-overlay'
};

const TIMINGS = {
	PULSE_DURATION: 700,
	SCROLL_DURATION: 700,
	SCROLL_MIN_DURATION: 150,
	SCROLL_DELAY: 50,
	SCROLL_RETRY: 250,
	SCROLL_LOAD: 80
};

const CLASSES = {
	PULSE: 'pulse',
	SHOW: 'show',
	NO_LOADER: 'no-loader',
	STORY_CARD_ACTIVE: 'story-card-active'
};

/**
 * Safely execute a function with error suppression
 */
const safeExecute = (fn) => {
	try {
		return fn();
	} catch (e) {
		// Silent fail for non-critical operations
	}
};

/**
 * Check if element should skip loader
 */
const hasNoLoader = (el) => 
	el?.classList.contains(CLASSES.NO_LOADER) || el?.dataset.noLoader !== undefined;

/**
 * Check if element is in an input context
 */
const isInputContext = (el) => {
	const tag = el?.tagName;
	return tag === 'INPUT' || tag === 'TEXTAREA' || el?.isContentEditable;
};

/**
 * Initialize choice form behaviors
 */
function initChoiceForms() {
	document.querySelectorAll(SELECTORS.CHOICE_FORM).forEach((form) => {
		const btn = form.querySelector(SELECTORS.SUBMIT_BTN);
		if (!btn) return;

		form.addEventListener('submit', (e) => {
			if (btn.disabled) {
				e.preventDefault();
				return;
			}
			btn.classList.add(CLASSES.PULSE);
			btn.disabled = true;
			safeExecute(showLoader);
			setTimeout(() => btn.classList.remove(CLASSES.PULSE), TIMINGS.PULSE_DURATION);
		});
	});
}

/**
 * Initialize keyboard shortcuts (1-9 for choice selection)
 */
function initKeyboardShortcuts() {
	window.addEventListener('keydown', (e) => {
		if (isInputContext(document.activeElement)) return;

		if (/^[1-9]$/.test(e.key)) {
			const idx = parseInt(e.key, 10) - 1;
			const choices = document.querySelectorAll(SELECTORS.CHOICE_BTN);
			if (idx < choices.length) {
				choices[idx].click();
			}
		}
	});
}

/**
 * Update story card active class (fallback for browsers without :has())
 */
function updateStoryCardActive() {
	safeExecute(() => {
		const hasStoryCard = document.querySelector(SELECTORS.STORY_CARD) !== null;
		document.body.classList.toggle(CLASSES.STORY_CARD_ACTIVE, hasStoryCard);
	});
}

/**
 * Smooth scroll to element with easing
 */
function smoothScrollToElement(el, durationMs = TIMINGS.SCROLL_DURATION) {
	if (!el) return;

	const start = window.scrollY || window.pageYOffset;
	const rect = el.getBoundingClientRect();
	let target = rect.top + start;

	// Account for scroll-margin-top
	const computed = window.getComputedStyle(el);
	const marginTop = safeExecute(() => parseInt(computed.scrollMarginTop, 10)) || 0;
	target -= marginTop;

	const distance = target - start;
	const duration = Math.max(TIMINGS.SCROLL_MIN_DURATION, durationMs);
	let startTime = null;

	const easeInOutCubic = (t) => 
		t < 0.5 ? 4 * t * t * t : 1 - Math.pow(-2 * t + 2, 3) / 2;

	const step = (ts) => {
		if (startTime === null) startTime = ts;
		const elapsed = ts - startTime;
		const progress = Math.min(1, elapsed / duration);
		const eased = easeInOutCubic(progress);
		window.scrollTo(0, Math.round(start + distance * eased));
		if (elapsed < duration) window.requestAnimationFrame(step);
	};

	window.requestAnimationFrame(step);
}

/**
 * Scroll to active content anchor
 */
function scrollToActiveContent() {
	const el = document.getElementById(SELECTORS.ACTIVE_CONTENT);
	if (!el) return;
	setTimeout(() => smoothScrollToElement(el), TIMINGS.SCROLL_DELAY);
}

/**
 * Initialize scroll behavior
 */
function initScrollBehavior() {
	if (!document.getElementById(SELECTORS.ACTIVE_CONTENT)) return;

	scrollToActiveContent();
	setTimeout(scrollToActiveContent, TIMINGS.SCROLL_RETRY);
	window.addEventListener('load', () => 
		setTimeout(scrollToActiveContent, TIMINGS.SCROLL_LOAD)
	);
}

/**
 * Ensure loader element exists in DOM
 */
function ensureLoader() {
	const existing = document.getElementById(SELECTORS.LOADER);
	if (existing) return existing;

	const div = document.createElement('div');
	div.id = SELECTORS.LOADER;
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

/**
 * Show loading overlay
 */
function showLoader() {
  try {
    if (window.showLoader) {
      window.showLoader();
      return;
    }
  } catch (e) {}
  // fallback to existing DOM implementation if no window API
  safeExecute(() => {
    const loader = ensureLoader();
    loader.classList.add(CLASSES.SHOW);
    loader.setAttribute('aria-busy', 'true');
  });
}

/**
 * Hide loading overlay
 */
function hideLoader() {
  try {
    if (window.hideLoader) {
      window.hideLoader();
      return;
    }
  } catch (e) {}
  safeExecute(() => {
    const loader = document.getElementById(SELECTORS.LOADER);
    if (!loader) return;
    loader.classList.remove(CLASSES.SHOW);
    loader.setAttribute('aria-busy', 'false');
  });
}

/**
 * Check if link is internal and should trigger loader
 */
function isInternalLink(anchor) {
	const href = anchor.getAttribute('href');
	if (!href || href.startsWith('#') || href.startsWith('mailto:') || href.startsWith('tel:')) {
		return false;
	}
	if (anchor.target && anchor.target !== '' && anchor.target !== '_self') {
		return false;
	}
	
	return safeExecute(() => {
		const url = new URL(anchor.href, window.location.href);
		return url.origin === window.location.origin;
	}) ?? false;
}

/**
 * Find closest anchor element from event target
 */
function findAnchorElement(target) {
	let el = target;
	while (el && el.tagName !== 'A') {
		el = el.parentElement;
	}
	return el?.tagName === 'A' ? el : null;
}

/**
 * Initialize loader for navigation events
 */
function initLoaderBehavior() {
	// Show loader on internal link clicks
	document.addEventListener('click', (e) => {
		safeExecute(() => {
			if (e.metaKey || e.ctrlKey || e.shiftKey || e.altKey) return;
			
			const anchor = findAnchorElement(e.target);
			if (!anchor || hasNoLoader(anchor)) return;
			
			if (isInternalLink(anchor)) {
				showLoader();
			}
		});
	}, true);

	// Show loader on form submissions
	document.addEventListener('submit', (e) => {
		safeExecute(() => {
			const form = e.target;
			// Skip if not a real form submit or canceled
			if (!(form instanceof HTMLFormElement)) return;
			if (e.defaultPrevented) return;
			if (hasNoLoader(form)) return;
			showLoader();
		});
	});


	// Hide loader on page load
	window.addEventListener('load', hideLoader);

	// Hide loader on back/forward navigation (bfcache)
	window.addEventListener('pageshow', hideLoader);
}

/**
 * Initialize all site behaviors
 */
function initSite() {
	initChoiceForms();
	initKeyboardShortcuts();
	updateStoryCardActive();
	initScrollBehavior();
	initLoaderBehavior();
}

// Initialize when DOM is ready
if (document.readyState === 'loading') {
	document.addEventListener('DOMContentLoaded', initSite);
} else {
	initSite();
}
