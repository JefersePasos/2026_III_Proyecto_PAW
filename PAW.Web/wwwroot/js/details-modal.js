// Abre el modal de detalle: pide la Partial View por AJAX y la inserta en el modal.
// Uso: <button data-details-url="/Product/Details/1" data-details-title="Product details">
(function () {
    const modalEl = document.getElementById('detailsModal');
    if (!modalEl) return;

    const body = modalEl.querySelector('.modal-body');
    const title = modalEl.querySelector('.modal-title');
    const modal = new bootstrap.Modal(modalEl);

    document.querySelectorAll('[data-details-url]').forEach(function (btn) {
        btn.addEventListener('click', async function () {
            title.textContent = btn.dataset.detailsTitle || 'Details';
            body.innerHTML = '<div class="text-center text-muted py-4">Loading...</div>';
            modal.show();

            try {
                const response = await fetch(btn.dataset.detailsUrl, {
                    headers: { 'X-Requested-With': 'XMLHttpRequest' }
                });
                if (!response.ok) throw new Error('HTTP ' + response.status);
                body.innerHTML = await response.text();
            } catch (e) {
                body.innerHTML = '<div class="alert alert-danger mb-0">The details could not be loaded.</div>';
            }
        });
    });
})();
