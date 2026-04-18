(function () {
    if (typeof window === 'undefined' || typeof window.fetch !== 'function') return;

    function getCsrfToken() {
        const meta = document.querySelector('meta[name="csrf-token"]');
        const token = meta ? meta.getAttribute('content') : null;
        return token && token.trim() ? token.trim() : null;
    }

    function isSameOrigin(url) {
        try {
            if (typeof url === 'string') {
                if (url.startsWith('/') || url.startsWith('./') || url.startsWith('../')) return true;
                const u = new URL(url, window.location.href);
                return u.origin === window.location.origin;
            }
            if (url && typeof url.url === 'string') {
                const u = new URL(url.url, window.location.href);
                return u.origin === window.location.origin;
            }
        } catch {
        }
        return false;
    }

    function setHeader(headers, name, value) {
        if (!headers) return { [name]: value };
        if (headers instanceof Headers) {
            if (!headers.has(name)) headers.set(name, value);
            return headers;
        }
        if (Array.isArray(headers)) {
            const has = headers.some(h => Array.isArray(h) && String(h[0]).toLowerCase() === name.toLowerCase());
            if (!has) headers.push([name, value]);
            return headers;
        }
        const existingKeys = Object.keys(headers);
        const exists = existingKeys.some(k => k.toLowerCase() === name.toLowerCase());
        if (!exists) headers[name] = value;
        return headers;
    }

    const originalFetch = window.fetch.bind(window);
    window.fetch = function (input, init) {
        const options = init ? { ...init } : {};
        const method = String(options.method || 'GET').toUpperCase();
        const isUnsafe = method !== 'GET' && method !== 'HEAD' && method !== 'OPTIONS' && method !== 'TRACE';

        if (isUnsafe && isSameOrigin(input)) {
            const token = getCsrfToken();
            if (token) {
                options.headers = setHeader(options.headers, 'RequestVerificationToken', token);
            }
        }

        return originalFetch(input, options);
    };
})();

function toggleReaction(buttonElement, kindoId, reactionType) {
    const classMap = { 'PlantedSeed': 'active-seed', 'MovedMe': 'active-heart', 'WillDoThis': 'active-fire' };
    const activeClass = classMap[reactionType] || 'active';

    const countSpan = buttonElement.querySelector('.count');
    if (!countSpan) return;
    let currentCount = parseInt(countSpan.innerText) || 0;
    const isActive = buttonElement.classList.contains(activeClass);

    if (isActive) {
        buttonElement.classList.remove(activeClass);
        countSpan.innerText = Math.max(0, currentCount - 1);
    } else {
        buttonElement.classList.add(activeClass);
        countSpan.innerText = currentCount + 1;
    }

    fetch(`/api/kindos/${kindoId}/reactions/${reactionType}`, { 
        method: 'POST',
        headers: {
            'X-Requested-With': 'XMLHttpRequest'
        }
    })
    .then(async response => {
        if (response.status === 401) {
            window.location.href = '/Auth/Login';
            return null;
        }
        if (!response.ok) throw new Error("Server error");
        return response.json();
    })
    .then(data => {
        if (!data) return;
        const camelKey = reactionType.charAt(0).toLowerCase() + reactionType.slice(1);
        const serverCount = data.counts[camelKey] ?? data.counts[reactionType];
        if (serverCount !== undefined) countSpan.innerText = serverCount;
        data.added ? buttonElement.classList.add(activeClass) : buttonElement.classList.remove(activeClass);
    })
    .catch(error => {
        console.error("Error toggling reaction:", error);
        if (isActive) {
            buttonElement.classList.add(activeClass);
            countSpan.innerText = currentCount;
        } else {
            buttonElement.classList.remove(activeClass);
            countSpan.innerText = currentCount;
        }
    });
}

window.toggleReadMore = function(btn) {
    const container = btn.closest('.kindo-description-container');
    if (!container) return;

    const shortText = container.querySelector('.short-text');
    const fullText = container.querySelector('.full-text');
    
    if (shortText && fullText) {
        if (shortText.style.display !== 'none') {
            shortText.style.display = 'none';
            fullText.style.display = 'inline';
            btn.innerText = 'Show less';
        } else {
            shortText.style.display = 'inline';
            fullText.style.display = 'none';
            btn.innerText = 'Read more';
        }
    }
};

window.toggleKindoMenu = function(kindoId) {
    document.querySelectorAll('.kindo-dropdown').forEach(el => {
        if (el.id !== 'kindo-menu-' + kindoId) el.style.display = 'none';
    });
    const menu = document.getElementById('kindo-menu-' + kindoId);
    if (!menu) return;
    menu.style.display = menu.style.display === 'none' ? 'block' : 'none';
};

document.addEventListener('click', function(e) {
    if (!e.target.closest('.kindo-menu-wrapper')) {
        document.querySelectorAll('.kindo-dropdown').forEach(el => el.style.display = 'none');
    }
});

window.toggleSaveKindo = async function(kindoId, btn) {
    try {
        const response = await fetch(`/Kindos/ToggleSave/${kindoId}`, {
            method: 'POST',
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        });
        if (response.ok) {
            const data = await response.json();
            const label = btn.querySelector('span');
            if (label) label.textContent = data.saved ? 'Unsave' : 'Save Kindo';
            window.showSaveToast(data.saved ? 'Kindo saved!' : 'Kindo unsaved.');
            const dropdown = btn.closest('.kindo-dropdown');
            if (dropdown) dropdown.style.display = 'none';
        } else if (response.status === 401) {
            window.location.href = '/Auth/Login';
        }
    } catch (err) {
        console.error('Save failed:', err);
    }
};

window.showSaveToast = function(msg) {
    const toast = document.createElement('div');
    toast.textContent = msg;
    toast.style.cssText = 'position:fixed;bottom:2rem;left:50%;transform:translateX(-50%);background:#1e293b;color:white;padding:0.75rem 1.5rem;border-radius:10px;font-weight:600;font-size:0.9rem;z-index:9999;box-shadow:0 8px 20px rgba(0,0,0,0.25);animation:fadeInUp 0.3s ease;';
    document.body.appendChild(toast);
    setTimeout(() => toast.remove(), 2000);
};