using System.Security.Claims;
using Microsoft.AspNetCore;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Central.AgentOAuth;

public static class AgentOAuthEndpoints
{
    private const string ServerScheme = OpenIddictServerAspNetCoreDefaults.AuthenticationScheme;
    public static void MapCentralAgentOAuth(this WebApplication app)
    {
        var options = app.Services.GetRequiredService<AgentOAuthOptions>();
        app.MapMethods("/oauth/authorize", ["GET", "POST"], async (HttpContext http, IAntiforgery csrf,
            AgentOAuthReceiver receiver, AgentBrowserSession sessions) =>
        {
            var request = http.GetOpenIddictServerRequest()!;
            var client = options.Clients.SingleOrDefault(c => c.ClientId == request.ClientId);
            // Chrome also checks form-action on the redirect after consent. Only
            // a callback registered for this client may join the form policy.
            var callback = client?.RedirectUris.FirstOrDefault(uri => uri == request.RedirectUri);
            Secure(http, callback);
            var remembered = request.HasPromptValue("login") ? null : sessions.Read(http);
            if (http.Request.Method == "GET")
            {
                if (request.HasPromptValue("none")) return ProtocolError(Errors.LoginRequired);
                if (client is null) return ProtocolError(Errors.InvalidClient);
                var tokens = csrf.GetAndStoreTokens(http);
                string Encode(string? value) => HtmlEncoder.Default.Encode(value ?? "");
                var body = new StringBuilder("""
                    <!doctype html><html lang="pt-BR"><head><meta charset="utf-8">
                    <meta name="viewport" content="width=device-width, initial-scale=1">
                    <title>Autorizar agente · Central Yeshua</title>
                    <link rel="stylesheet" href="/spa/styles/yeshua-ui.css?view=agent-oauth">
                    </head><body id="app" class="yeshua-agent-consent"><main class="yeshua-auth-page">
                    <header class="yeshua-auth-brand"><div><strong>Play Sistemas Inteligentes</strong><span>Central Yeshua</span></div></header>
                    <section id="login-screen" class="yeshua-auth-panel" aria-labelledby="consent-title">
                    <h1 id="consent-title">Autorizar agente externo</h1>
                    <dl class="yeshua-agent-details"><dt>Aplicativo</dt><dd>
                    """);
                body.Append(Encode(client.DisplayName)).Append("</dd><dt>Retorno após autorizar</dt><dd>")
                    .Append(Encode(request.RedirectUri)).Append("</dd></dl><h2 class=\"yeshua-agent-heading\">Permissões solicitadas</h2><ul class=\"yeshua-agent-permissions\">");
                foreach (var scope in request.GetScopes())
                    body.Append("<li>").Append(Encode(scope switch
                    {
                        "business:discover" => "Usar os aplicativos com a mesma sessão e os mesmos acessos da Central",
                        "offline_access" => "Renovar o acesso do agente por até sete dias",
                        DatacenterDelegation.Scope => "Administrar todo o datacenter: consultar evidências e bancos, controlar agentes, tarefas e deploys. Exige concessão global explícita na Central",
                        _ when scope.StartsWith("application:", StringComparison.Ordinal) => "Usar " + scope["application:".Length..] + " com seus acessos atuais",
                        _ => scope
                    })).Append("</li>");
                body.Append("</ul>")
                    .Append(request.GetScopes().Contains(DatacenterDelegation.Scope)
                        ? "<p>Você pode entrar e usar os aplicativos com seus acessos atuais. As ferramentas administrativas abrangem a instalação e seus tenants e só estarão disponíveis se sua conta tiver a permissão global na Central. Consentir não concede essa permissão. A renovação pode ser revogada na Central.</p>"
                        : "<p>O agente executará como você no seu tenant, sujeito aos acessos atuais. A renovação pode ser revogada na Central.</p>")
                    .Append("<form class=\"yeshua-auth-form\" autocomplete=\"on\" method=\"post\" action=\"/oauth/authorize\">");
                foreach (var key in new[] { "client_id", "redirect_uri", "response_type", "response_mode", "scope", "state", "code_challenge", "code_challenge_method", "resource", "prompt" })
                {
                    var value = (string?)request.GetParameter(key);
                    if (value is not null) body.Append("<input type=\"hidden\" name=\"").Append(key).Append("\" value=\"").Append(Encode(value)).Append("\">");
                }
                body.Append("<input type=\"hidden\" name=\"").Append(Encode(tokens.FormFieldName)).Append("\" value=\"").Append(Encode(tokens.RequestToken)).Append("\">");
                if (remembered is null)
                    body.Append("<div class=\"yeshua-auth-field\"><label for=\"username\">Login da Central</label><input id=\"username\" name=\"username\" type=\"email\" autocomplete=\"username\" autocapitalize=\"none\" spellcheck=\"false\" required></div>")
                        .Append("<div class=\"yeshua-auth-field\"><label for=\"password\">Senha</label><input id=\"password\" name=\"password\" type=\"password\" autocomplete=\"current-password\" required></div>")
                        .Append("<label><input type=\"checkbox\" name=\"remember\" value=\"yes\"> Manter conectado neste navegador por 90 dias</label>");
                else
                    body.Append("<p>Continuar como <strong>").Append(Encode(remembered.FindFirst("login")?.Value))
                        .Append("</strong></p><button class=\"yeshua-button-secondary\" type=\"submit\" name=\"decision\" value=\"switch\" formnovalidate>Trocar de conta</button>");
                body.Append("<p>Ao autorizar você confirma o cliente, os aplicativos e o acesso solicitado acima.</p>")
                    .Append("<button class=\"yeshua-button-primary yeshua-auth-submit\" type=\"submit\" name=\"decision\" value=\"allow\">Autorizar este agente</button><button class=\"yeshua-button-secondary yeshua-auth-submit\" type=\"submit\" name=\"decision\" value=\"deny\" formnovalidate>Negar</button></form></section></main></body></html>");
                return Results.Content(body.ToString(), "text/html; charset=utf-8");
            }
            try { await csrf.ValidateRequestAsync(http); }
            catch (AntiforgeryValidationException) { return Results.BadRequest(new { error = "invalid_request" }); }
            var form = await http.Request.ReadFormAsync(http.RequestAborted);
            if (form["decision"] == "switch")
            {
                sessions.Forget(http);
                var fields = new[] { "client_id", "redirect_uri", "response_type", "response_mode", "scope", "state", "code_challenge", "code_challenge_method", "resource" };
                return Results.Redirect("/oauth/authorize" + QueryString.Create(fields.Select(key => new KeyValuePair<string, string?>(key, (string?)request.GetParameter(key)))));
            }
            if (form["decision"] != "allow") return ProtocolError(Errors.AccessDenied);
            var principal = remembered is null
                ? await receiver.AuthorizeAsync(request.ClientId!, request.GetScopes(), form["username"]!, form["password"]!, http.RequestAborted)
                : await receiver.AuthorizeBrowserAsync(remembered, request.ClientId!, request.GetScopes(), http.RequestAborted);
            if (principal is null)
            {
                if (remembered is not null) sessions.Forget(http);
                return ProtocolError(Errors.AccessDenied);
            }
            if (remembered is null && form["remember"] == "yes") sessions.Remember(http, principal);
            return Results.SignIn(principal, authenticationScheme: ServerScheme);
        }).AllowAnonymous();
        app.MapPost("/oauth/token", async (HttpContext http, AgentOAuthReceiver receiver) =>
        {
            Secure(http);
            var request = http.GetOpenIddictServerRequest()!;
            if (!request.IsAuthorizationCodeGrantType() && !request.IsRefreshTokenGrantType()) return ProtocolError(Errors.UnsupportedGrantType);
            var authentication = await http.AuthenticateAsync(ServerScheme);
            if (authentication.Principal is null) return ProtocolError(Errors.InvalidGrant);
            var principal = await receiver.RenewAsync(authentication.Principal, request.ClientId!, http.RequestAborted);
            return principal is null ? ProtocolError(Errors.InvalidGrant) : Results.SignIn(principal, authenticationScheme: ServerScheme);
        }).AllowAnonymous();
        app.MapGet(new Uri(AgentOAuthRegistration.MetadataUri(options)).AbsolutePath, (HttpContext http) =>
        {
            Secure(http);
            http.Response.Headers.CacheControl = "no-store";
            return Results.Json(AgentResourceAuthentication.Metadata(options));
        }).AllowAnonymous();
        app.MapPost("/yapi/agents/execute", async (HttpContext http, Central.BusinessMcp.ExecuteBusinessOperation command,
            Central.BusinessMcp.BusinessMcpReceiver receiver) =>
        {
            Secure(http);
            try { return Results.Json(await receiver.ExecuteAsync(http.User, command, http.RequestAborted)); }
            catch (Central.BusinessMcp.BusinessAccessException) { return Results.Unauthorized(); }
        }).RequireAuthorization(AgentOAuthOptions.ResourcePolicy);
        // A regular Central session owns grant management. No OAuth delegate, Admin
        // inference, tenant/user form field, or guessed grant ID can revoke another owner.
        var management = app.MapGroup("/yapi/agents").RequireAuthorization(policy => policy.RequireAuthenticatedUser()
            .RequireClaim("tokenOrigin", "Central").RequireClaim("application", "Central"));
        management.MapGet("/grants", async (HttpContext http, AgentOAuthReceiver receiver) =>
        {
            Secure(http); var (owner, tenant) = Owner(http.User);
            return Results.Json(await receiver.ListAsync(owner, tenant, http.RequestAborted));
        });
        management.MapPost("/revoke", async (HttpContext http, RevokeAgentGrant command, AgentOAuthReceiver receiver) =>
        {
            Secure(http); var (owner, tenant) = Owner(http.User);
            return await receiver.RevokeAsync(command, owner, tenant, http.RequestAborted) ? Results.NoContent() : Results.NotFound();
        });
    }
    private static (int, int) Owner(ClaimsPrincipal user) =>
        (int.TryParse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var owner) ? owner : 0,
         int.TryParse(user.FindFirst("tenantId")?.Value, out var tenant) ? tenant : 0);
    private static IResult ProtocolError(string error) => Results.Forbid(new AuthenticationProperties(new Dictionary<string, string?>
        { [OpenIddictServerAspNetCoreConstants.Properties.Error] = error }), [ServerScheme]);
    private static void Secure(HttpContext http, string? registeredCallback = null)
    {
        http.Response.Headers.CacheControl = "no-store";
        http.Response.Headers.Pragma = "no-cache";
        var formDestinations = registeredCallback is null ? "'self'"
            : "'self' " + new Uri(registeredCallback).GetLeftPart(UriPartial.Path);
        http.Response.Headers["Content-Security-Policy"] =
            $"default-src 'none'; style-src 'self'; form-action {formDestinations}; frame-ancestors 'none'; base-uri 'none'";
        http.Response.Headers["X-Frame-Options"] = "DENY";
        http.Response.Headers["Referrer-Policy"] = "no-referrer";
        http.Response.Headers["X-Content-Type-Options"] = "nosniff";
    }
}
