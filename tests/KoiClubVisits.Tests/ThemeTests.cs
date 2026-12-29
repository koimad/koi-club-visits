using System.Net;
using System.Text.RegularExpressions;
using KoiClubVisits.Web;
using Microsoft.AspNetCore.Mvc.Testing;

namespace KoiClubVisits.Tests;

public sealed class ThemeTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private HttpClient CreateClient() => factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"),
        AllowAutoRedirect = false
    });

    private static async Task<HttpResponseMessage> ApplyAsync(HttpClient client, string id, string returnUrl = "/login")
    {
        var html = await client.GetStringAsync("/");
        var token = Regex.Match(html, "name=\"__RequestVerificationToken\" value=\"([^\"]+)\"").Groups[1].Value;
        Assert.NotEmpty(token);
        return await client.PostAsync("/theme", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["theme"] = id,
            ["returnUrl"] = returnUrl,
            ["__RequestVerificationToken"] = token
        }));
    }

    [Fact]
    public async Task AllThemesRenderOnEveryPageAndCanBeForgotten()
    {
        using var client = CreateClient();
        using var first = await client.GetAsync("/");
        Assert.Contains("lang=\"en-GB\" data-theme=\"go-sanke\"", await first.Content.ReadAsStringAsync());
        Assert.All(first.Headers.GetValues("Set-Cookie"), cookie => Assert.StartsWith(".AspNetCore.Antiforgery.", cookie));
        Assert.Equal(13, SiteTheme.Choices.Count);

        foreach (var theme in SiteTheme.Choices.Where(theme => theme != SiteTheme.Default))
        {
            using var saved = await ApplyAsync(client, theme.Id);
            Assert.Equal(HttpStatusCode.Found, saved.StatusCode);
            Assert.Equal("/login", saved.Headers.Location?.OriginalString);
            var cookie = Assert.Single(saved.Headers.GetValues("Set-Cookie")).ToLowerInvariant();
            Assert.StartsWith($"koiclubvisits.theme={theme.Id};", cookie);
            Assert.Contains("max-age=15552000", cookie);
            Assert.Contains("secure", cookie);
            Assert.Contains("httponly", cookie);
            Assert.Contains("samesite=lax", cookie);
            Assert.Contains("path=/", cookie);
            Assert.DoesNotContain("domain=", cookie);
            foreach (var path in new[] { "/", "/login", "/register", "/cookies" })
            {
                using var page = await client.GetAsync(path);
                var html = await page.EnsureSuccessStatusCode().Content.ReadAsStringAsync();
                Assert.Contains($"lang=\"en-GB\" data-theme=\"{theme.Id}\"", html);
                Assert.True(page.Headers.CacheControl?.NoStore);
                Assert.False(page.Headers.Contains("Set-Cookie"));
                if (path == "/")
                {
                    Assert.Contains($"Three {theme.Name} koi", html);
                    if (theme.Id == "showa")
                    {
                        Assert.Contains("Kindai", html);
                    }
                }
            }
        }

        using var reset = await ApplyAsync(client, "go-sanke");
        Assert.Contains("1970", Assert.Single(reset.Headers.GetValues("Set-Cookie")));
        Assert.Contains("lang=\"en-GB\" data-theme=\"go-sanke\"", await client.GetStringAsync("/"));
    }

    [Fact]
    public async Task BlockedCookiesCannotSaveATheme()
    {
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false,
            HandleCookies = false
        });
        using var response = await ApplyAsync(client, "kujaku");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.DoesNotContain(response.Headers, header => header.Key == "Set-Cookie"
            && header.Value.Any(value => value.StartsWith(SiteTheme.CookieName, StringComparison.Ordinal)));
        Assert.Contains("lang=\"en-GB\" data-theme=\"go-sanke\"", await client.GetStringAsync("/"));
    }
    [Fact]
    public async Task RejectsInvalidChoicesExternalRedirectsAndMissingTokens()
    {
        using var client = CreateClient();
        client.DefaultRequestHeaders.Add("Cookie", "KoiClubVisits.Theme=unknown");
        Assert.Contains("lang=\"en-GB\" data-theme=\"go-sanke\"", await client.GetStringAsync("/"));
        using var invalid = await ApplyAsync(client, "other");
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        using var external = await ApplyAsync(client, "asagi", "//example.com");
        Assert.Equal(HttpStatusCode.BadRequest, external.StatusCode);
        using var unprotected = await client.PostAsync("/theme", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["theme"] = "asagi",
            ["returnUrl"] = "/"
        }));
        Assert.Equal(HttpStatusCode.BadRequest, unprotected.StatusCode);
    }
}
