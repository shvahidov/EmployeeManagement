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
