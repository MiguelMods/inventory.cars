// @ClaudeCode: touch here - side menu: collapse on desktop (remembered), slide-in on mobile
(function () {
    'use strict';

    const root = document.documentElement;
    const collapseBtn = document.getElementById('sidebarCollapseBtn');
    const openBtn = document.getElementById('sidebarOpenBtn');
    const backdrop = document.getElementById('sidebarBackdrop');
    const mobileQuery = window.matchMedia('(max-width: 991.98px)');

    if (collapseBtn) {
        collapseBtn.addEventListener('click', function () {
            if (mobileQuery.matches) {
                root.classList.remove('sidebar-open');
                return;
            }

            const collapsed = root.classList.toggle('sidebar-collapsed');
            localStorage.setItem('sidebarCollapsed', collapsed ? '1' : '0');
        });
    }

    if (openBtn) {
        openBtn.addEventListener('click', function () {
            root.classList.add('sidebar-open');
        });
    }

    if (backdrop) {
        backdrop.addEventListener('click', function () {
            root.classList.remove('sidebar-open');
        });
    }

    document.addEventListener('keydown', function (event) {
        if (event.key === 'Escape') {
            root.classList.remove('sidebar-open');
        }
    });
})();
