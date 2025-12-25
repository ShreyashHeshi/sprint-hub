// Session storage interop used by AuthService
window.pmInterop = {
    setSessionItem: (key, value) => {
        try { sessionStorage.setItem(key, value); }
        catch (e) { console.warn('pmInterop.setSessionItem failed', e); }
    },
    getSessionItem: (key) => {
        try { return sessionStorage.getItem(key); }
        catch (e) { console.warn('pmInterop.getSessionItem failed', e); return null; }
    },
    removeSessionItem: (key) => {
        try { sessionStorage.removeItem(key); }
        catch (e) { console.warn('pmInterop.removeSessionItem failed', e); }
    },
    setLocalItem: (key, value) => {
        try { localStorage.setItem(key, value); }
        catch (e) { console.warn('pmInterop.setLocalItem failed', e); }
    },
    getLocalItem: (key) => {
        try { return localStorage.getItem(key); }
        catch (e) { console.warn('pmInterop.getLocalItem failed', e); return null; }
    },
    removeLocalItem: (key) => {
        try { localStorage.removeItem(key); }
        catch (e) { console.warn('pmInterop.removeLocalItem failed', e); }
    }
};  

// sidebarInterop: initialize toggle button, persist collapsed state in sessionStorage,
// expose toggle() and reset() for C# to call.
window.sidebarInterop = (function () {
    const COLLAPSED_KEY = 'sidebar_collapsed';

    function init() {
        try {
            const sidebar = document.getElementById('sidebar');
            if (!sidebar) return;

            // add toggle button if not present
            let toggle = document.getElementById('sidebarToggle');
            if (!toggle) {
                toggle = document.createElement('button');
                toggle.id = 'sidebarToggle';
                toggle.className = 'sidebar-toggle';
                toggle.setAttribute('aria-label', 'Toggle sidebar');
                toggle.innerHTML = '<span></span><span></span><span></span>';
                // insert at top of page so user can always toggle
                document.body.insertBefore(toggle, document.body.firstChild);
            }

            // restore persisted collapsed state
            const stored = sessionStorage.getItem(COLLAPSED_KEY);
            if (stored === 'true') sidebar.classList.add('collapsed');
            else sidebar.classList.remove('collapsed');

            // click handler
            toggle.onclick = function () {
                sidebar.classList.toggle('collapsed');
                const isCollapsed = sidebar.classList.contains('collapsed');
                sessionStorage.setItem(COLLAPSED_KEY, isCollapsed ? 'true' : 'false');
            };

            // collapse on small devices when a nav link is clicked
            const links = sidebar.querySelectorAll('.nav-link');
            links.forEach(l => {
                l.addEventListener('click', function () {
                    if (window.innerWidth < 768) {
                        sidebar.classList.add('collapsed');
                        sessionStorage.setItem(COLLAPSED_KEY, 'true');
                    }
                });
            });

            // ensure toggle is visible on large screens
            window.addEventListener('resize', function () {
                // nothing to do here for now; retained for future behavior
            }, { passive: true });
        } catch (e) {
            console.warn('sidebarInterop.init failed', e);
        }
    }

    function toggle() {
        try {
            const sidebar = document.getElementById('sidebar');
            if (!sidebar) return;
            sidebar.classList.toggle('collapsed');
            const isCollapsed = sidebar.classList.contains('collapsed');
            sessionStorage.setItem(COLLAPSED_KEY, isCollapsed ? 'true' : 'false');
        } catch (e) {
            console.warn('sidebarInterop.toggle failed', e);
        }
    }

    function reset() {
        try {
            const sidebar = document.getElementById('sidebar');
            if (sidebar) sidebar.classList.remove('collapsed');
            sessionStorage.removeItem(COLLAPSED_KEY);
        } catch (e) {
            console.warn('sidebarInterop.reset failed', e);
        }
    }

    return {
        init: init,
        toggle: toggle,
        reset: reset
    };
})();