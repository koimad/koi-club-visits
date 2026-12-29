# Koi Club Visits

## Blazor rendering

The web app supports static server-side rendering by default, plus Interactive Server and Interactive WebAssembly rendering. Set a render mode on a page or component when it is added:

```razor
@rendermode InteractiveServer
```

```razor
@rendermode InteractiveWebAssembly
```

Place routable pages that need WebAssembly rendering in `src/KoiClubVisits.Web.Client`. The server app scans that assembly for routes. Components rendered with Interactive WebAssembly must use services and APIs available in the browser; server-only dependencies belong in the web host.

## Koi themes

Run `dotnet run --project src/KoiClubVisits.Web --launch-profile http` and open http://localhost:5142/. Choose **Theme** in the header, select a variety and apply it. Go Sanke is the default. **Forget my theme** deletes the preference.

The server selects an allow-listed theme before rendering. The first-party preference cookie expires 180 days after selection. The antiforgery session cookie protects form submissions. See `/cookies` for details. Use HTTPS in deployment and preserve the original HTTPS scheme when configuring a trusted reverse proxy. Keep personalised HTML out of shared caches.

Run `dotnet test` to verify server rendering, cookie handling and protected form submissions. When changing themes, keep the registry in `SiteTheme.cs`, CSS palettes, full-size images and thumbnails in sync.
