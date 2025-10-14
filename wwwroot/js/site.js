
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
			try { if (typeof showloader === 'function') showloader(); } catch (e) {}
			// small delay so the pulse is visible before navigation
			setTimeout(function () { btn.classList.remove('pulse'); }, 700);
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

	// Load background images with fallback
	function getRandomActImage() {
		const actImages = [
			'/img/random/1.webp', 
			'/img/random/2.webp', 
			'/img/random/3.webp',
			'/img/random/4.webp', 
			'/img/random/5.webp',
			'/img/random/6.webp',
			'/img/random/7.webp',
			'/img/random/8.webp',
			'/img/random/9.webp'
		];
		return actImages[Math.floor(Math.random() * actImages.length)];
	}

	function loadBackground(element, candidates) {
		function applyImageWithOptimalSizing(element, url, img) {
			console.log('Successfully loaded background:', url, 'dimensions:', img.naturalWidth + 'x' + img.naturalHeight);
			
			// Detect if image is square/small and needs stretching
			const isSquareOrSmall = img.naturalWidth <= 600 || img.naturalHeight <= 600;
			const aspectRatio = img.naturalWidth / img.naturalHeight;
			const isVeryWide = aspectRatio > 2;
			const isVeryTall = aspectRatio < 0.5;
			
			element.style.backgroundImage = 'url("' + url + '")';
			
			// Apply optimal background-size based on image characteristics
			if (isSquareOrSmall || isVeryTall) {
				element.style.backgroundSize = 'cover'; // Stretch small/square images to fill
			} else if (isVeryWide) {
				element.style.backgroundSize = '100% auto'; // Fit wide images to width
			} else {
				element.style.backgroundSize = 'cover'; // Default: cover for good proportions
			}
			
			element.classList.add('bg-loaded');
		}

		function tryLoad(urls) {
			if (!urls.length) {
				// If all original candidates fail, try random act images
				console.log('All specific candidates failed, trying random fallback images');
				tryRandomActImage();
				return;
			}
			var url = urls.shift();
			console.log('Attempting to load background:', url);
			var img = new Image();
			img.onload = function () {
				applyImageWithOptimalSizing(element, url, img);
			};
			img.onerror = function () { 
				console.log('Failed to load background:', url);
				tryLoad(urls); 
			};
			img.src = url;
		}

		function tryRandomActImage(attempts = 0) {
			if (attempts >= 2) {
				console.log('All fallback attempts failed, using CSS gradient fallback');
				element.classList.add('bg-loaded'); // Still add class for CSS styling
				return;
			}
			
			const randomAct = getRandomActImage();
			console.log('Attempting fallback image:', randomAct.substring(0, 50) + '...', 'attempt:', attempts + 1);
				const img = new Image();
			img.onload = function () {
				console.log('Successfully loaded fallback');
				applyImageWithOptimalSizing(element, randomAct, img);
			};
			img.onerror = function () {
				console.log('Failed to load fallback');
				tryRandomActImage(attempts + 1);
			};
			img.src = randomAct;
		}

		// Filter out empty candidates and start loading
		const validCandidates = candidates.filter(Boolean);
		if (validCandidates.length === 0) {
			console.log('No valid candidates provided, using random act images');
			tryRandomActImage();
		} else {
			tryLoad(validCandidates.slice());
		}
	}

	// Story act backgrounds
	const storyCard = document.querySelector('.story-card[data-bg]');
	if (storyCard) {
		const candidates = (storyCard.getAttribute('data-bg') || '').split('|').filter(Boolean);
		console.log('Story card candidates:', candidates);
		loadBackground(storyCard, candidates);
	}

	// Home page background
	const homeContainer = document.querySelector('.home-container');
	if (homeContainer) {
		// Always try the original image first, then fallback to theme-specific if it fails
		loadBackground(homeContainer, ['/img/indexbg.webp']);
	}

	// Play-specific initializer (pagination, any dynamic DOM that only exists in Play)
	function initPlayContent() {
		// Simple client-side pagination for story list
		const perPage = 4;
		const items = Array.from(document.querySelectorAll('.story-list-item'));
		const pager = document.getElementById('story-pagination');

		if (!pager || !items.length) return;

		// Clear existing pager (useful when reinserting via AJAX)
		pager.innerHTML = '';

		const pages = Math.max(1, Math.ceil(items.length / perPage));

		function renderPage(page) {
			items.forEach((it, idx) => {
				const start = (page - 1) * perPage;
				const end = start + perPage;
				it.style.display = (idx >= start && idx < end) ? '' : 'none';
			});
			Array.from(pager.children).forEach(li => li.classList.remove('active'));
			const active = pager.querySelector('[data-page="' + page + '"]');
			if (active) active.classList.add('active');
		}

		for (let p = 1; p <= pages; p++) {
			const li = document.createElement('li');
			li.className = 'page-item' + (p === 1 ? ' active' : '');
			li.dataset.page = p;
			const a = document.createElement('a');
			a.className = 'page-link';
			a.href = '#';
			a.textContent = p;
			a.addEventListener('click', function (e) {
				e.preventDefault();
				renderPage(p);
			});
			li.appendChild(a);
			pager.appendChild(li);
		}

		renderPage(1);
	}

	/* ---------- Smooth scroll and story-card active toggle ---------- */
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

	// Toggle fallback body class when a .story-card is present (for browsers without :has())
	function updateStoryCardActive() {
		try {
			const hasStoryCard = document.querySelector('.story-card') !== null;
			if (hasStoryCard) document.body.classList.add('story-card-active');
			else document.body.classList.remove('story-card-active');
		} catch (e) { /* ignore */ }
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

	function showloader() {
		try {
			const l = _ensureLoader();
			// Make visible via CSS class and update ARIA
			l.classList.add('show');
			l.setAttribute('aria-hidden', 'false');
		} catch (e) { /* ignore */ }
	}

	function hideloader() {
		try {
			const l = document.getElementById('sg-loader-overlay');
			if (!l) return;
			// Hide visually via CSS and update ARIA
			l.classList.remove('show');
			l.setAttribute('aria-hidden', 'true');
		} catch (e) { /* ignore */ }
	}

	// Scroll to Play content (smoother duration)
	function scrollToPlayContent() {
		const el = document.getElementById('play-content-anchor');
		if (!el) return;
		// small delay to let layout and images settle; kept short for responsiveness
		setTimeout(function () { smoothScrollToElement(el, 700); }, 50);
	}

	// Helper: replace or insert play fragment into current page
	function insertPlayFragment(fragmentRoot, sourceUrl) {
		const anchor = document.getElementById('play-content-anchor');
		if (anchor) {
			// Replace existing play fragment
			anchor.replaceWith(fragmentRoot);
		} else {
			// Insert after chooser container or at end of main
			const container = document.querySelector('.home-container') || document.querySelector('main') || document.body;
			container.appendChild(fragmentRoot);
		}
		// Run play-specific initializers
		try { initPlayContent(); } catch (e) { console.warn('initPlayContent failed', e); }
		// Update story-card active state and other global bits
		try { updateStoryCardActive(); } catch (e) {}
		// Scroll to the newly inserted fragment
		try { scrollToPlayContent(); } catch (e) {}
	}

	// Intercept Play navigation and fetch fragment via AJAX when possible
	function enablePlayAjaxNavigation() {
		// Intercept links that load Play content: either explicit mode=play or the NewGame action
		const playChooserLinks = Array.from(document.querySelectorAll('a[href*="mode=play"], a[href*="/Game/NewGame"]'));
		if (!playChooserLinks.length) return;

		playChooserLinks.forEach(function (lnk) {
			lnk.addEventListener('click', function (ev) {
				// Only intercept same-origin GET navigations without modifiers
				if (ev.defaultPrevented) return;
				if (ev.metaKey || ev.ctrlKey || ev.shiftKey || ev.altKey) return; // allow open in new tab
				const url = lnk.href;
				// Basic sanity: must be same-origin
				const loc = window.location;
				try {
					const u = new URL(url, loc.href);
					if (u.origin !== loc.origin) return; // cross-origin - don't intercept
				} catch (e) { return; }

				ev.preventDefault();
				try { sessionStorage.setItem('storygame:scrollToPlay', '1'); } catch (e) {}
				try { sessionStorage.setItem('storygame:scrollPosBeforeNav', String(window.scrollY || window.pageYOffset || 0)); } catch (e) {}
				try { if (typeof showloader === 'function') showloader(); } catch (e) {}

				// Fetch target page, parse the play fragment, and insert it
				fetch(url, { credentials: 'same-origin', headers: { 'X-Requested-With': 'XMLHttpRequest' } })
					.then(function (res) {
						if (!res.ok) throw new Error('Network response not ok');
						return res.text();
					})
					.then(function (htmlText) {
						const parser = new DOMParser();
						const doc = parser.parseFromString(htmlText, 'text/html');
						// Find the fragment by id in the fetched document
						const frag = doc.getElementById('play-content-anchor');
						if (!frag) {
							// nothing to do; fall back to full navigation
							window.location.href = url;
							return;
						}
						// Clone the node into current document
						const cloned = document.importNode(frag, true);
						insertPlayFragment(cloned, url);
						// Ensure the play fragment gets the intended background image
						try {
							// Prefer any .home-container inside the fragment, otherwise fall back to page container
							const targetBgEl = cloned.querySelector('.home-container') || document.querySelector('.home-container');
							if (targetBgEl && typeof loadBackground === 'function') {
								// Load the index background specifically for Play
								loadBackground(targetBgEl, ['/img/indexbg.webp']);
							}
						} catch (e) { console.warn('Failed to apply play background', e); }
						// Update history so back/forward works
						try { history.pushState({}, doc.title || '', url); } catch (e) {}
						// Hide loader after a small delay to allow transitions
						setTimeout(function () { try { hideloader(); } catch (e) {} }, 120);
					})
					.catch(function (err) {
						console.warn('AJAX Play navigation failed, falling back to full navigation', err);
						// If anything fails, just navigate normally
						window.location.href = url;
					});
			});
		});
	}

	// Run on initial load (we're already inside DOMContentLoaded handler)
	updateStoryCardActive();
	// If server rendered Play content is present, or if a prior navigation set a sessionStorage flag,
	// scroll to it. This covers full-page navigations where our JS must re-run after a normal load.
	let shouldScroll = false;
	try { shouldScroll = sessionStorage.getItem('storygame:scrollToPlay') === '1'; } catch (e) { shouldScroll = false; }
	if (document.getElementById('play-content-anchor') || shouldScroll) {
		// If the caller saved a scroll position before navigation, restore it immediately
		try {
			const saved = sessionStorage.getItem('storygame:scrollPosBeforeNav');
			if (saved !== null) {
				const y = parseInt(saved, 10) || 0;
				window.scrollTo(0, y);
				// clear the saved pos
				sessionStorage.removeItem('storygame:scrollPosBeforeNav');
			}
		} catch (e) { /* ignore */ }
		// Clear the scroll flag so repeated loads don't keep scrolling
		try { sessionStorage.removeItem('storygame:scrollToPlay'); } catch (e) {}
		scrollToPlayContent();
		// Retry after layout/images settle on slower devices
		setTimeout(scrollToPlayContent, 250);
		// Also attempt after full load (images/fonts)
		window.addEventListener('load', function () { setTimeout(scrollToPlayContent, 80); });
	}

	// Initialize play-specific behaviors if play content exists now
	try { initPlayContent(); } catch (e) { /* ignore if not present */ }

	// Enable AJAX progressive navigation for Play chooser links
	try { enablePlayAjaxNavigation(); } catch (e) { /* ignore */ }

	// Also run on history navigation
	window.addEventListener('popstate', function () { updateStoryCardActive(); });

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
			try { showloader(); } catch (err) {}
		} catch (err) { /* ignore */ }
	}, true);

	// Show loader on form submit unless opted-out
	document.addEventListener('submit', function (e) {
		try {
			const frm = e.target;
			if (!(frm && frm.tagName === 'FORM')) return;
			if (frm.classList.contains('no-loader') || frm.dataset.noLoader !== undefined) return;
			try { showloader(); } catch (err) {}
		} catch (err) { /* ignore */ }
	}, true);

	// Hook any Play chooser links (href contains mode=play). When clicked, set a sessionStorage
	// flag so a full-page navigation can remember to scroll after load.
	const playLinks = Array.from(document.querySelectorAll('a[href*="mode=play"]'));
	playLinks.forEach(function (lnk) {
		lnk.addEventListener('click', function () {
			try { sessionStorage.setItem('storygame:scrollToPlay', '1'); } catch (e) {}
			try { sessionStorage.setItem('storygame:scrollPosBeforeNav', String(window.scrollY || window.pageYOffset || 0)); } catch (e) {}
			try { if (typeof showloader === 'function') showloader(); } catch (e) {}
			// Also attempt an in-page delayed scroll for SPA-ish flows
			setTimeout(scrollToPlayContent, 200);
		});
	});

	// Ensure loader is hidden after full load
	window.addEventListener('load', function () { try { hideloader(); } catch (e) {} });

	// expose for debugging
	window.__updateStoryCardActive = updateStoryCardActive;
	window.__scrollToPlayContent = scrollToPlayContent;
}

if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', initSite);
} else {
    // Document already parsed
    initSite();
}
