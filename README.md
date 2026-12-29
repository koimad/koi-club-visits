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
