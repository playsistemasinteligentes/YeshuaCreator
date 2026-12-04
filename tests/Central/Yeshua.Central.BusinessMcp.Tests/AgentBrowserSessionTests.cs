using System.Net;
using System.Security.Claims;
using Central.AgentOAuth;
using Microsoft.AspNetCore.Http;

namespace Yeshua.Central.BusinessMcp.Tests;

public sealed partial class AgentOAuthFlowTests
{
    [Fact]
    public async Task RememberedBrowserReusesCurrentCentralIdentityButStillRequiresConsent()
    {
        await using var host = await Host.Start(); using var browser = host.Client();
        using var login = await host.Consent(browser, Authorization(), remember: true);
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
        var cookie = Assert.Single(login.Headers.GetValues("Set-Cookie"), value => value.StartsWith(AgentBrowserSession.CookieName + "="));
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("synthetic-password", cookie);
        browser.DefaultRequestHeaders.Add("Cookie", cookie.Split(';')[0]);
        using var page = await browser.GetAsync("/oauth/authorize?" + Query(Authorization()));
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        var html = await page.Content.ReadAsStringAsync();
        Assert.Contains("Continuar como", html); Assert.Contains("owner@example.test", html);
        Assert.Contains("Trocar de conta", html); Assert.DoesNotContain("name=\"password\"", html);
        Assert.Null(page.Headers.Location); // Remembering a browser never skips consent.
        using var approved = await host.Consent(browser, Authorization(), username: "", password: "");
        Assert.Equal(HttpStatusCode.Redirect, approved.StatusCode);
        Assert.Contains("code=", approved.Headers.Location!.Query);
        Assert.Equal(1, host.Identity.LoginCalls); Assert.Equal(1, host.Identity.ResolveCalls);
        using var protectedApi = await browser.GetAsync("/business/mcp");
        Assert.Equal(HttpStatusCode.Unauthorized, protectedApi.StatusCode); // Browser cookie is never an API bearer.
    }

    [Fact]
    public async Task RememberedBrowserHonorsCurrentAccountAndExplicitAccountSwitch()
    {
        await using var host = await Host.Start(); using var browser = host.Client();
        using var login = await host.Consent(browser, Authorization(), remember: true);
        browser.DefaultRequestHeaders.Add("Cookie", Assert.Single(login.Headers.GetValues("Set-Cookie")).Split(';')[0]);
        var forced = Authorization(); forced["prompt"] = "login";
        using var page = await browser.GetAsync("/oauth/authorize?" + Query(forced));
        Assert.Contains("name=\"password\"", await page.Content.ReadAsStringAsync());
        using var switched = await host.Consent(browser, Authorization(), "switch", username: "", password: "");
        Assert.StartsWith("/oauth/authorize?", switched.Headers.Location!.OriginalString);
        Assert.Contains(AgentBrowserSession.CookieName + "=;", Assert.Single(switched.Headers.GetValues("Set-Cookie")));
        Assert.Equal(1, host.Identity.LoginCalls); Assert.Equal(0, host.Identity.ResolveCalls);
        host.Identity.Tenant = 8; // Existing Central session reader now rejects the remembered account.
        using var denied = await host.Consent(browser, Authorization(), username: "", password: "");
        Assert.Equal("access_denied", DecodeQuery(denied.Headers.Location!)["error"]);
        Assert.Contains(AgentBrowserSession.CookieName + "=;", Assert.Single(denied.Headers.GetValues("Set-Cookie")));
    }

    [Fact]
    public async Task RememberedIdentityNeverRetainsRevokedDatacenterPermissions()
    {
        await using var host = await Host.Start(datacenterClient: true); using var browser = host.Client();
        host.Identity.DatacenterPermissions.Add("datacenter.administrar");
        var authorization = Authorization(); authorization["scope"] = "business:discover datacenter:admin offline_access";
        using var login = await host.Consent(browser, authorization, remember: true);
        Assert.Contains("code=", login.Headers.Location!.Query);
        browser.DefaultRequestHeaders.Add("Cookie", Assert.Single(login.Headers.GetValues("Set-Cookie")).Split(';')[0]);
        host.Identity.DatacenterPermissions.Clear();
        using var ordinary = await host.Consent(browser, authorization, username: "", password: "");
        Assert.Equal(1, host.Identity.LoginCalls); Assert.Equal(1, host.Identity.ResolveCalls);
        var tokens = await host.Exchange(DecodeQuery(ordinary.Headers.Location!)["code"]);
        var jwt = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler()
            .ReadJwtToken(tokens.GetProperty("access_token").GetString());
        Assert.DoesNotContain(jwt.Claims, claim => claim.Type == DatacenterDelegation.PermissionClaim);
        Assert.Equal(1, host.Identity.LoginCalls); Assert.Equal(2, host.Identity.ResolveCalls);
    }

    [Fact]
    public async Task OrdinaryLoginDoesNotRememberTheBrowserUnlessRequested()
    {
        await using var host = await Host.Start(); using var browser = host.Client();
        using var login = await host.Consent(browser, Authorization());
        Assert.False(login.Headers.TryGetValues("Set-Cookie", out var cookies)
            && cookies.Any(value => value.StartsWith(AgentBrowserSession.CookieName + "=")));
    }

    [Fact]
    public void BrowserIdentitySurvivesRecreationButExpiresAbsolutelyAndRejectsAnotherKey()
    {
        var time = new BrowserClock(); var options = new AgentOAuthOptions { Issuer = Issuer };
        var session = new AgentBrowserSession(options, Root, time); var http = new DefaultHttpContext();
        session.Remember(http, new ClaimsPrincipal(new ClaimsIdentity(new[] {
            new Claim("sub", "17"), new Claim("tenantId", "7"), new Claim("email", "owner@example.test") })));
        var cookie = http.Response.Headers.SetCookie.ToString().Split(';')[0];
        var request = new DefaultHttpContext(); request.Request.Headers.Cookie = cookie;
        Assert.NotNull(new AgentBrowserSession(options, Root, time).Read(request));
        Assert.Null(new AgentBrowserSession(options, Root + "different-key", time).Read(request));
        time.Now = time.Now.AddDays(89);
        Assert.NotNull(session.Read(request));
        time.Now = time.Now.AddDays(1).AddSeconds(1);
        Assert.Null(session.Read(request));
    }

    private sealed class BrowserClock : TimeProvider
    {
        public DateTimeOffset Now = DateTimeOffset.UtcNow;
        public override DateTimeOffset GetUtcNow() => Now;
    }
}
