(function () {
    function setHeaderCartCount(count) {
        const cartCountEl = document.getElementById('cartCount');
        if (!cartCountEl) return;

        const safeCount = Number.isFinite(Number(count)) ? Math.max(0, Number(count)) : 0;
        cartCountEl.textContent = safeCount.toString();
        cartCountEl.setAttribute('data-server-count', safeCount.toString());
        cartCountEl.style.display = 'flex';
        cartCountEl.style.visibility = 'visible';
        cartCountEl.style.opacity = '1';
    }

    async function refreshHeaderCartCount() {
        try {
            const response = await fetch('/Cart/GetCartCount', {
                method: 'GET',
                cache: 'no-store',
                headers: { 'X-Requested-With': 'XMLHttpRequest' }
            });

            if (!response.ok) return;

            const data = await response.json();
            setHeaderCartCount(data?.count ?? 0);
        } catch (error) {
            console.error('refreshHeaderCartCount error:', error);
        }
    }

    window.updateHeaderCartCount = setHeaderCartCount;
    window.refreshHeaderCartCount = refreshHeaderCartCount;

    document.addEventListener('DOMContentLoaded', function () {
        refreshHeaderCartCount();
    });
})();
