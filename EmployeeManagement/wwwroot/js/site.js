// Переключатель светлой и тёмной темы.
(function () {
    'use strict';

    var storageKey = 'workflow-theme';
    var root = document.documentElement;
    var toggle = document.querySelector('[data-theme-toggle]');

    if (!toggle) {
        return;
    }

    function applyTheme(theme) {
        root.setAttribute('data-bs-theme', theme);
        toggle.setAttribute('aria-pressed', theme === 'dark' ? 'true' : 'false');
    }

    applyTheme(root.getAttribute('data-bs-theme') === 'dark' ? 'dark' : 'light');

    toggle.addEventListener('click', function () {
        var next = root.getAttribute('data-bs-theme') === 'dark'
            ? 'light'
            : 'dark';

        applyTheme(next);

        try {
            localStorage.setItem(storageKey, next);
        } catch (e) {
            /* localStorage может быть недоступен */
        }
    });
})();

(function () {
    'use strict';

    document.addEventListener('submit', function (event) {
        var form = event.target;
        var submitButton = form.querySelector('[type="submit"]');

        if (!submitButton || submitButton.disabled) {
            return;
        }

        submitButton.disabled = true;
        submitButton.setAttribute('aria-busy', 'true');
        submitButton.classList.add('is-loading');
        submitButton.dataset.originalText = submitButton.textContent;
        submitButton.textContent = 'Сохранение...';
    }, true);
})();
