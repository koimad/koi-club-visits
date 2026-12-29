using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace KoiClubVisits.Web;

public sealed record SiteTheme(string Id, string Name)
{
    public const string CookieName = "KoiClubVisits.Theme";
    public const int LifetimeDays = 180;

    public static readonly SiteTheme Default = new("go-sanke", "Go Sanke");

    public static IReadOnlyList<SiteTheme> Choices { get; } =
    [
        Default,
        new("golden-corn", "Golden Corn"),
        new("asagi", "Asagi"),
        new("ochiba-shigure", "Ochiba Shigure"),
        new("yamabuki-ogon", "Yamabuki Ogon"),
        new("ki-utsuri", "Ki Utsuri"),
        new("kujaku", "Kujaku"),
        new("kin-ginrin-showa", "Kin Ginrin Showa"),
        new("goshiki", "Goshiki"),
        new("budo-goromo", "Budo Goromo"),
        new("showa", "Showa"),
        new("beni-kikokuryu", "Beni Kikokuryu"),
        new("shusui", "Shusui")
    ];

    public string ImageDescription => Id switch
    {
        "showa" => "Three Showa koi with red and white over black. A traditional dark Showa above, a balanced pattern on the left and a white-rich Kindai on the right.",
        "beni-kikokuryu" => "Three Beni Kikokuryu koi with flowing black and red markings on metallic silver skin.",
        "shusui" => "Three Shusui koi with pale blue backs, rows of navy dorsal scales and orange flanks.",
        _ => $"Three {Name} koi swimming in a pond"
    };

    private static SiteTheme? Find(string? id) => Choices.FirstOrDefault(theme => theme.Id == id);

    public static SiteTheme Read(HttpRequest request) => Find(request.Cookies[CookieName]) ?? Default;

    public static IResult Save(HttpContext context, [FromForm] string theme, [FromForm] string returnUrl)
    {
        if (Find(theme) is not { } choice || !RedirectHttpResult.IsLocalUrl(returnUrl))
        {
            return Results.BadRequest("Invalid theme or return address.");
        }

        var options = new CookieOptions
        {
            Path = "/",
            HttpOnly = true,
            Secure = context.Request.IsHttps,
            SameSite = SameSiteMode.Lax
        };

        context.Response.Headers.CacheControl = "private, no-store";
        if (choice == Default)
        {
            context.Response.Cookies.Delete(CookieName, options);
        }
        else
        {
            options.MaxAge = TimeSpan.FromDays(LifetimeDays);
            context.Response.Cookies.Append(CookieName, choice.Id, options);
        }

        return Results.LocalRedirect(returnUrl);
    }
}
