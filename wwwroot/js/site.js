// Gamified interactive behaviors for StoryGame
document.addEventListener('DOMContentLoaded', function () {
	// Prevent double submits and add click animations
	document.querySelectorAll('.choice-form').forEach(function (form) {
		var btn = form.querySelector('button[type="submit"]');
		form.addEventListener('submit', function (e) {
			if (btn.disabled) {
				e.preventDefault();
				return;
			}
			// visual feedback
			btn.classList.add('pulse');
			btn.disabled = true;
			// small delay so the pulse is visible before navigation
			setTimeout(function () { btn.classList.remove('pulse'); }, 700);
		});
	});

	// Keyboard shortcuts: number keys select choices (1..9)
	window.addEventListener('keydown', function (e) {
		// Ignore when focus is on input elements
		var tag = document.activeElement.tagName;
		if (tag === 'INPUT' || tag === 'TEXTAREA' || document.activeElement.isContentEditable) return;

		var key = e.key;
		if (/^[1-9]$/.test(key)) {
			var idx = parseInt(key, 10) - 1;
			var choices = Array.from(document.querySelectorAll('.choice-btn'));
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
	var storyCard = document.querySelector('.story-card[data-bg]');
	if (storyCard) {
		var candidates = (storyCard.getAttribute('data-bg') || '').split('|').filter(Boolean);
		console.log('Story card candidates:', candidates);
		loadBackground(storyCard, candidates);
	}

	// Home page background
	var homeContainer = document.querySelector('.home-container');
	if (homeContainer) {
		// Always try the original image first, then fallback to theme-specific if it fails
		loadBackground(homeContainer, ['/img/indexbg.webp']);
	}

	// Simple client-side pagination for story list
	(function initStoryPagination() {
		const perPage = 4;
		const items = Array.from(document.querySelectorAll('.story-list-item'));
		const pager = document.getElementById('story-pagination');

		if (!pager || !items.length) return;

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
	})();
});
