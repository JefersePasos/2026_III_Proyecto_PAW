// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


// Menu lateral en pantallas pequenas
(function () {
    var sidebar = document.getElementById('sidebar');
    var backdrop = document.getElementById('sidebarBackdrop');
    var toggle = document.getElementById('sidebarToggle');
    if (!sidebar || !backdrop || !toggle) return;

    function setOpen(open) {
        sidebar.classList.toggle('is-open', open);
        backdrop.classList.toggle('is-open', open);
        toggle.setAttribute('aria-expanded', open ? 'true' : 'false');
    }

    toggle.addEventListener('click', function () { setOpen(!sidebar.classList.contains('is-open')); });
    backdrop.addEventListener('click', function () { setOpen(false); });
    document.addEventListener('keydown', function (e) { if (e.key === 'Escape') setOpen(false); });
})();


// ==========================================================================
// Tipo de cambio (USD -> CRC)
// Se carga desde JavaScript (no desde el controller) y se cachea en el navegador:
//   1. Memoria: si ya hay una peticion en curso, todos reutilizan la misma promesa.
//   2. localStorage: se guarda la respuesta hasta la siguiente actualizacion de la API
//      (esta publica una vez al dia), con un minimo de 1 hora entre peticiones.
//   3. Si la red falla, se muestra el ultimo valor guardado (marcado como "saved").
// ==========================================================================
const ExchangeRate = (function () {
    const API_URL = 'https://open.er-api.com/v6/latest/USD';
    const CACHE_KEY = 'paw.exchangeRate.v1';
    const MIN_TTL_MS = 60 * 60 * 1000;          // minimo 1 hora entre peticiones
    const MAX_TTL_MS = 24 * 60 * 60 * 1000;     // maximo 24 horas
    const FORCE_COOLDOWN_MS = 60 * 1000;        // el boton de refrescar espera 1 minuto

    let inflight = null;                        // cache en memoria (peticion en curso)

    function readCache() {
        try {
            const raw = localStorage.getItem(CACHE_KEY);
            return raw ? JSON.parse(raw) : null;
        } catch (e) {
            return null;                        // localStorage bloqueado o JSON invalido
        }
    }

    function writeCache(entry) {
        try {
            localStorage.setItem(CACHE_KEY, JSON.stringify(entry));
        } catch (e) { /* sin espacio o bloqueado: se sigue sin cache */ }
    }

    // Carga el tipo de cambio. Devuelve { rate, updatedUtc, fetchedAt, source }
    // source: 'cache' | 'network' | 'stale'
    async function getExchangeRate(forceRefresh) {
        const cached = readCache();
        const now = Date.now();

        if (cached) {
            const fresh = now < cached.expiresAt;
            const coolingDown = forceRefresh && (now - cached.fetchedAt) < FORCE_COOLDOWN_MS;
            if ((fresh && !forceRefresh) || coolingDown) {
                return Object.assign({ source: 'cache' }, cached);
            }
        }

        if (inflight) return inflight;

        inflight = fetch(API_URL)
            .then(function (response) {
                if (!response.ok) throw new Error('HTTP ' + response.status);
                return response.json();
            })
            .then(function (json) {
                const rate = json && json.rates && json.rates.CRC;
                if (json.result !== 'success' || typeof rate !== 'number') {
                    throw new Error('Unexpected response');
                }

                const nextUpdateMs = (json.time_next_update_unix || 0) * 1000;
                const ttl = Math.min(Math.max(nextUpdateMs - Date.now(), MIN_TTL_MS), MAX_TTL_MS);
                const entry = {
                    rate: rate,
                    updatedUtc: json.time_last_update_utc,
                    fetchedAt: Date.now(),
                    expiresAt: Date.now() + ttl
                };
                writeCache(entry);
                return Object.assign({ source: 'network' }, entry);
            })
            .catch(function (error) {
                if (cached) return Object.assign({ source: 'stale' }, cached);
                throw error;
            })
            .finally(function () { inflight = null; });

        return inflight;
    }

    function formatRate(rate) {
        return new Intl.NumberFormat('es-CR', {
            style: 'currency', currency: 'CRC', minimumFractionDigits: 2, maximumFractionDigits: 2
        }).format(rate);
    }

    function render(widget, data) {
        const sources = { network: 'live', cache: 'saved today', stale: 'saved (offline)' };
        const updated = data.updatedUtc
            ? new Date(data.updatedUtc).toLocaleDateString('en-US', { month: 'short', day: 'numeric' })
            : '';

        widget.dataset.state = data.source === 'stale' ? 'stale' : 'ok';
        widget.querySelector('#fxValue').innerHTML = '<small>$1 =</small> ' + formatRate(data.rate);
        widget.querySelector('#fxMeta').textContent =
            (updated ? 'Updated ' + updated + ' \u00b7 ' : '') + sources[data.source];
    }

    function renderError(widget) {
        widget.dataset.state = 'error';
        widget.querySelector('#fxValue').textContent = 'Unavailable';
        widget.querySelector('#fxMeta').textContent = 'Could not load the rate';
    }

    async function load(widget, forceRefresh) {
        widget.dataset.state = 'loading';
        try {
            render(widget, await getExchangeRate(forceRefresh));
        } catch (e) {
            renderError(widget);
        }
    }

    function init() {
        const widget = document.getElementById('exchangeRate');
        if (!widget) return;

        const refresh = document.getElementById('fxRefresh');
        if (refresh) refresh.addEventListener('click', function () { load(widget, true); });

        load(widget, false);
    }

    return { init: init, getExchangeRate: getExchangeRate };
})();

ExchangeRate.init();
