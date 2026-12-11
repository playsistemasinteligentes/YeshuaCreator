import { recordDiagnosticAction } from './diagnostic-session.js?v=20261210-reproduction01';
import { loadDataMenu, buildMenu, showModuleLoadError } from './menu.js?v=20261117-support03';
import { buildCrud } from './crud.js?v=20260926-userarea01';
import { buildRegister } from './viewsScripts/register.js?v=20260926-auth-central01';
import { buildForgot } from './viewsScripts/forgot.js?v=20260926-auth-central01';
import {
    bindApplicationSelector,
    getAuthenticationApi,
    initializeApplicationContext
} from './application-context.js';
import { preloadInstalledVersion } from './release-footer.js?v=20261117-support03';
import { bindUserArea } from './user-area.js?v=20261210-reproduction01';


export async function handleRouting(hash) {

    const token = localStorage.getItem('token');
    const app = document.getElementById('app');

    const publicRoutes = ['#login', '#register', '#forgot'];
    const route = hash || '#login';

    // Login, cadastro e recuperacao pertencem ao host compartilhado Central.
    await initializeApplicationContext();

    if (!token && !publicRoutes.includes(route)) {
        location.hash = '#login';
        return;
    }

    document.body.classList.toggle('yeshua-auth-active', publicRoutes.includes(route));

    if (await tryHandleCustomPage(route)) {
        recordDiagnosticAction('Navigate', undefined, 'Navigation');
        return;
    }

    let pageRendered = false;
    try {
        const viewVersion = publicRoutes.includes(route) ? '?v=20261016-auth-layout01' : '?v=20261117-support03';
        const res = await fetch(`views/${route.replace('#', '')}.html${viewVersion}`, { cache: 'no-cache' });
        if (!res.ok) throw new Error('Página não encontrada...');

        const html = await res.text();
        app.innerHTML = html;
        if (publicRoutes.includes(route)) window.scrollTo(0, 0);
        pageRendered = true;

        await attachEvents(route);
        recordDiagnosticAction('Navigate', undefined, 'Navigation');
    } catch (err) {
        console.error('Falha ao carregar rota.', err);
        if (pageRendered && route === '#dashboard') {
            showModuleLoadError(err);
            return;
        }

        app.innerHTML = `
            <main class="mx-auto mt-16 max-w-lg px-4">
                <section class="border border-red-200 bg-white p-6 shadow-sm">
                    <h1 class="text-lg font-semibold text-gray-900">Não foi possível carregar esta página</h1>
                    <p class="mt-2 text-sm text-gray-600">A navegação continua disponível. Tente novamente.</p>
                    <button type="button" id="retry-route" class="mt-4 bg-blue-600 px-4 py-2 text-white hover:bg-blue-700" title="Tentar novamente">
                        <i class="fa-solid fa-rotate-right mr-2"></i>Tentar novamente
                    </button>
                </section>
            </main>`;
        document.getElementById('retry-route')?.addEventListener('click', () => location.reload());
    }
}

async function attachEvents(route) {
    if (route === '#login') {
        const form = document.getElementById('login-form');
        form?.addEventListener('submit', async (e) => {
            e.preventDefault();
            const login = document.getElementById('email')?.value;
            const password = document.getElementById('password')?.value;

            try {
                const res = await fetch(`${getAuthenticationApi()}/Login`, {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ login, password }),
                });

                const data = await res.json();
                if (res.ok && data.token) {
                    localStorage.setItem('token', data.token);
                    const payload = JSON.parse(atob(data.token.split('.')[1]));
                    localStorage.setItem('tokenExp', payload.exp * 1000);
                    if (new URLSearchParams(location.search).has('app')) {
                        const url = new URL(location.href);
                        url.hash = 'dashboard';
                        history.replaceState(null, '', url);
                        location.reload();
                        return;
                    }
                    location.hash = '#dashboard';
                } else {
                    alert('Login inválido');
                }
            } catch (err) {
                console.error('Erro:', err);
                alert('Erro de conexão.');
            }
        });
    }

    if (route === '#dashboard') {
        await initializeApplicationContext(true);
        bindApplicationSelector();
        bindUserArea();
        preloadInstalledVersion();
        buildCrud();
        buildMenu();
        if (await loadDataMenu() === false) return;
        if (typeof window.yeshuaExtensions?.dashboard === 'function') {
            await window.yeshuaExtensions.dashboard();
        }
    }

    if (route === '#register') {
        buildRegister();
    }

    if (route === '#forgot') {
        buildForgot();
    }


}

async function tryHandleCustomPage(route) {
    if (window.yeshuaAppExtensionReady) {
        await window.yeshuaAppExtensionReady;
    }

    const routeName = String(route || '').replace('#', '');
    const handler = window.yeshuaExtensions?.pages?.[routeName];
    if (typeof handler !== 'function') return false;

    await handler({ route });
    return true;
}
