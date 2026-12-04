using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using Central.AgentOAuth;
using Dominio.Security.Central;

namespace Yeshua.Central.BusinessMcp.Tests;

public sealed partial class AgentOAuthFlowTests
{
    [Fact]
    public async Task DatacenterScopeCannotPromoteAnOrdinaryTenantOwner()
    {
        await using var host = await Host.Start(datacenterClient: true, mcp: true, executableFixture: true, fixtureApplication: "Clinica");
        using var browser = host.Client();
        var request = Authorization(); request["scope"] = "business:discover datacenter:admin offline_access";
        using var response = await host.Consent(browser, request);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var query = DecodeQuery(response.Headers.Location!);
        Assert.True(query.ContainsKey("code"));
        var tokens = await host.Exchange(query["code"]);
        var access = tokens.GetProperty("access_token").GetString();
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(access);
        Assert.Contains(jwt.Claims, c => c.Type == "scope" && c.Value.Contains(DatacenterDelegation.Scope));
        Assert.DoesNotContain(jwt.Claims, c => c.Type == DatacenterDelegation.PermissionClaim);
        Assert.Equal("17", jwt.Claims.Single(c => c.Type == "sub").Value);
        Assert.Equal("7", jwt.Claims.Single(c => c.Type == "tenantId").Value);
        using var http = host.Client(); http.DefaultRequestHeaders.Authorization = new("Bearer", access);
        using var execution = await http.PostAsJsonAsync("/yapi/agents/execute", new
        {
            application = "Clinica", operation = "Sample.Commands.Execute",
            parameters = new { quantity = 2, items = new[] { new { kind = "A" } } }
        });
        Assert.Contains("completed", await execution.Content.ReadAsStringAsync());
        Assert.Equal(1, host.Destination.Calls);
        var refreshed = await host.Refresh(tokens.GetProperty("refresh_token").GetString()!);
        var fresh = new JwtSecurityTokenHandler().ReadJwtToken(refreshed.GetProperty("access_token").GetString());
        Assert.DoesNotContain(fresh.Claims, c => c.Type == DatacenterDelegation.PermissionClaim);
    }

    [Fact]
    public async Task ExplicitGlobalGrantIsDelegatedAndRevocationRemovesAuthorityWithoutBlockingNormalRenewal()
    {
        await using var host = await Host.Start(datacenterClient: true);
        host.Identity.DatacenterPermissions = [DatacenterPermissions.Administer];
        using var browser = host.Client();
        var request = Authorization(); request["scope"] = "business:discover datacenter:admin offline_access";
        using var response = await host.Consent(browser, request);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var tokens = await host.Exchange(DecodeQuery(response.Headers.Location!)["code"]);
        Assert.True(tokens.TryGetProperty("access_token", out var access), tokens.GetRawText());
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(access.GetString());
        Assert.Equal(DatacenterPermissions.Administer, jwt.Claims.Single(c => c.Type == DatacenterDelegation.PermissionClaim).Value);
        Assert.Contains(jwt.Claims, c => c.Type == "scope" && c.Value.Contains(DatacenterDelegation.Scope));
        Assert.InRange(tokens.GetProperty("expires_in").GetInt32(), 295, 300);
        Assert.Equal("Central,Clinica", jwt.Claims.Single(c => c.Type == "userCatalogs").Value);
        host.Identity.DatacenterPermissions = [];
        var refreshed = await host.Refresh(tokens.GetProperty("refresh_token").GetString()!);
        var fresh = new JwtSecurityTokenHandler().ReadJwtToken(refreshed.GetProperty("access_token").GetString());
        Assert.DoesNotContain(fresh.Claims, c => c.Type == DatacenterDelegation.PermissionClaim);
        Assert.Equal("Central,Clinica", fresh.Claims.Single(c => c.Type == "userCatalogs").Value);
        Assert.Equal("7", fresh.Claims.Single(c => c.Type == "tenantId").Value);
    }

    [Fact]
    public async Task OrdinaryAppConsentDoesNotCarryTheOwnersGlobalAuthority()
    {
        await using var host = await Host.Start(datacenterClient: true);
        host.Identity.DatacenterPermissions = [DatacenterPermissions.Administer];
        using var browser = host.Client();
        using var response = await host.Consent(browser, Authorization());
        var tokens = await host.Exchange(DecodeQuery(response.Headers.Location!)["code"]);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(tokens.GetProperty("access_token").GetString());
        Assert.DoesNotContain(jwt.Claims, c => c.Type == DatacenterDelegation.PermissionClaim);
        Assert.DoesNotContain(jwt.Claims, c => c.Type == "scope" && c.Value.Contains(DatacenterDelegation.Scope));
    }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ConventionalCentralTokenCarriesOnlyTheExplicitDatacenterGrant(bool granted)
    {
        var owner = new Command.UseCase.LoginOutputCommand
        {
            UserId = 17, tenantId = 7, email = "owner@example.test", catalogos = ["Central"], modulos = [],
            DatacenterPermissions = granted ? [DatacenterPermissions.Administer] : []
        };
        var settings = new JwtSettings { SecretKey = Root };
        var issued = CentralSessionTokenIssuer.Issue(owner, settings, TimeProvider.System);
        var parser = new JwtSecurityTokenHandler();
        var principal = parser.ValidateToken(issued.Token, new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = false, ValidateAudience = false,
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(Root)),
            ValidateLifetime = true
        }, out _);
        Assert.Equal(granted, principal.HasClaim(DatacenterDelegation.PermissionClaim, DatacenterPermissions.Administer));
        Assert.Equal(granted, DatacenterDelegation.IsAuthorized(principal));
        Assert.True(principal.IsInRole("Admin")); // This role alone must never grant datacenter authority.
    }

}
