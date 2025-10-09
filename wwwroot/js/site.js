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

	// HUD & progress update (simple heuristic: map StoryActId to percent)
	function updateHudFromStory() {
		var storyIdEl = document.getElementById('story-id');
		if (!storyIdEl) return;
		var id = parseInt(storyIdEl.getAttribute('data-story-act-id')||'0', 10) || 0;
		var percent = Math.min(100, Math.round((id % 10) * 10));
		var progressBar = document.getElementById('progress-bar');
		var hudProgress = document.getElementById('hud-progress');
		if (progressBar) {
			progressBar.style.width = percent + '%';
			progressBar.setAttribute('aria-valuenow', percent);
		}
		if (hudProgress) hudProgress.textContent = percent + '%';

		// small subtle animation on HUD level/hp for flavor
		var hudLevel = document.getElementById('hud-level');
		var hudHp = document.getElementById('hud-hp');
		if (hudLevel) hudLevel.textContent = Math.max(1, (id % 5) + 1);
		if (hudHp) hudHp.textContent = Math.max(10, 100 - (id % 7) * 8);
	}

	updateHudFromStory();

});
