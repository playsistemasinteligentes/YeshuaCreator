using System.Net;

namespace Yeshua.Central.BusinessMcp.Tests;

public sealed partial class AgentOAuthFlowTests
{
    [Fact]
    public async Task ConsentPageAndRedirectAllowOnlyTheRegisteredCallbackAndSameOriginStyles()
    {
        await using var host = await Host.Start();
        using var browser = host.Client();
        using var page = await browser.GetAsync("/oauth/authorize?" + Query(Authorization()));
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        AssertConsentPolicy(page);
        var html = await page.Content.ReadAsStringAsync();
        Assert.Contains("href=\"/spa/styles/yeshua-ui.css?view=agent-oauth\"", html);
        Assert.Contains("name=\"viewport\"", html);
        Assert.DoesNotContain("<script", html);
        Assert.DoesNotContain("style=", html);
        using var approved = await host.Consent(browser, Authorization());
        Assert.Equal(HttpStatusCode.Redirect, approved.StatusCode);
        Assert.StartsWith(Callback + "?", approved.Headers.Location!.OriginalString);
        AssertConsentPolicy(approved);
    }

    [Fact]
    public async Task DenialCanReturnToTheRegisteredClientButAnUnknownCallbackCannotJoinThePolicy()
    {
        await using var host = await Host.Start();
        using var browser = host.Client();
        using var denied = await host.Consent(browser, Authorization(), decision: "deny");
        Assert.Equal(HttpStatusCode.Redirect, denied.StatusCode);
        Assert.Equal("access_denied", DecodeQuery(denied.Headers.Location!)["error"]);
        AssertConsentPolicy(denied);

        var invalid = Authorization();
        invalid["redirect_uri"] = "https://evil.test/callback";
        using var rejected = await browser.GetAsync("/oauth/authorize?" + Query(invalid));
        Assert.Equal(HttpStatusCode.BadRequest, rejected.StatusCode);
        Assert.Null(rejected.Headers.Location);
        if (rejected.Headers.TryGetValues("Content-Security-Policy", out var policy))
            Assert.DoesNotContain("evil.test", string.Join(";", policy));
        Assert.DoesNotContain("<form", await rejected.Content.ReadAsStringAsync());
    }

    private static void AssertConsentPolicy(HttpResponseMessage response)
    {
        var policy = Assert.Single(response.Headers.GetValues("Content-Security-Policy"));
        Assert.Equal($"default-src 'none'; style-src 'self'; form-action 'self' {Callback}; frame-ancestors 'none'; base-uri 'none'", policy);
        Assert.Equal("no-referrer", Assert.Single(response.Headers.GetValues("Referrer-Policy")));
        Assert.Equal("DENY", Assert.Single(response.Headers.GetValues("X-Frame-Options")));
        Assert.True(response.Headers.CacheControl!.NoStore);
    }
}
