# DevCard Resume – Full-Stack Portfolio & Blog

A personal portfolio, resume, and blog website built as a full-stack solution. An **ASP.NET Core Web API (.NET 11)** serves all of the content, and a **React + Vite** frontend renders it with **Bootstrap 5.3.9**. The solution opens in **Visual Studio 2026** and runs both parts with one command.

## Features

- **Home and alternate home** pages with an about section, skills overview, testimonial carousel, and featured projects
- **Portfolio** with category filters (Web App, Mobile App, Frontend, Backend), filtered in the browser
- **Project case studies** with requirements, approach, results metrics, and a client testimonial
- **Services & pricing** with a package comparison table (tabs on mobile)
- **Resume** with experience, projects, skills, education, awards, languages, and interests
- **Blog** in two layouts (cards and list), with post pages and JavaScript code highlighting
- **Contact form** with server-side validation and field-level error messages
- **Dark mode** and **ten switchable colour themes**, both saved in the browser
- **Responsive layout** that collapses the sidebar into a menu on small screens

## Tech stack

| Layer | Technology |
|---|---|
| Backend | ASP.NET Core Web API on .NET 11, OpenAPI, CORS, data annotations |
| Frontend | React 19, Vite 8, React Router 7, Bootstrap 5.3.9, Swiper, highlight.js, Font Awesome 6 |
| Tooling | Visual Studio 2026 (`.slnx`), SPA proxy, ESLint 10 |

## Project structure

```
DevCardResumeWithReact/
├── DevCardResumeWithReact.slnx                 Solution file (open this in Visual Studio)
├── DevCardResumeWithReact.Server/              ASP.NET Core Web API
│   ├── Controllers/                            REST endpoints (one controller per resource)
│   ├── Models/                                 DTOs and request/response records
│   ├── Services/                               IPortfolioDataService and the seeded data source
│   ├── Program.cs                              Hosting, JSON, CORS, OpenAPI, SPA fallback
│   ├── appsettings.json                        CORS origins
│   └── DevCardResumeWithReact.Server.http      Sample requests for every endpoint
└── devcardresumewithreact.client/              React frontend (Vite)
    ├── public/assets/                          Theme stylesheets (theme-1 … theme-10), images
    ├── src/components/                         Layout, sidebar, cards, carousel, pricing table, theme panel
    ├── src/pages/                              One component per route
    ├── src/context/                            Dark mode and colour theme (React Context + localStorage)
    ├── src/hooks/useApi.js                     Data fetching hook (loading and error states)
    ├── src/services/api.js                     API client, with per-path caching
    └── vite.config.js                          Dev server, HTTPS certificate, /api proxy
```

## Getting started

### Prerequisites

- Visual Studio 2026 with the **ASP.NET and web development** and **JavaScript and TypeScript** workloads
- .NET 11 SDK
- Node.js 20.19 or later (required by Vite 8)

### Run from Visual Studio

1. Open `DevCardResumeWithReact.slnx`.
2. Set `DevCardResumeWithReact.Server` as the startup project and press **F5**.
3. The server starts the React dev server through the SPA proxy and opens the site at `https://localhost:60415`.

If the browser shows a certificate warning, trust the development certificate once:

```bash
dotnet dev-certs https --trust
```

### Run from the command line

Start the API:

```bash
cd DevCardResumeWithReact.Server
dotnet run
```

In a second terminal, start the client:

```bash
cd devcardresumewithreact.client
npm install
npm run dev
```

Open `https://localhost:60415` (client) or `http://localhost:5107` (API alone).

## Ports

| Service | URL | Defined in |
|---|---|---|
| API (HTTP) | `http://localhost:5107` | `Properties/launchSettings.json` |
| API (HTTPS) | `https://localhost:7262` | `Properties/launchSettings.json` |
| Client dev server | `https://localhost:60415` | `DevCardResumeWithReact.Server.csproj` (`SpaProxyServerUrl`) |

The client forwards every `/api` request to the API through the Vite proxy in `vite.config.js`. The proxy target is read from `ASPNETCORE_URLS`, which Visual Studio sets from `launchSettings.json`.

## API endpoints

All endpoints return JSON with camelCase property names.

| Method | Route | Description |
|---|---|---|
| GET | `/api/profile` | Name, bio, photos, email, social links, and skill groups |
| GET | `/api/projects` | All projects. Optional `?category=webapp\|mobileapp\|frontend\|backend` |
| GET | `/api/projects/{slug}` | One project with its full case study. `404` if the slug is unknown |
| GET | `/api/blog` | Blog post list (without bodies) |
| GET | `/api/blog/{slug}` | One post with its body and optional code sample. `404` if unknown |
| GET | `/api/services` | Service packages and the feature comparison matrix |
| GET | `/api/resume` | Resume data: experience, projects, skills, education, awards, languages, interests |
| GET | `/api/testimonials` | Testimonials for the carousel |
| POST | `/api/contact` | Submit the contact form. `202 Accepted` on success, `400` with field errors if invalid |
| GET | `/openapi/v1.json` | OpenAPI document (Development only) |

The `POST /api/contact` body is:

```json
{
  "name": "Jane Doe",
  "email": "jane@example.com",
  "service": "Standard",
  "message": "Hi, I would like to discuss a project."
}
```

Open `DevCardResumeWithReact.Server.http` in Visual Studio and click **Send Request** to try each endpoint.

## Configuration

**CORS origins** are set in `DevCardResumeWithReact.Server/appsettings.json`:

```json
"Cors": {
  "AllowedOrigins": [ "http://localhost:5173", "https://localhost:60415" ]
}
```

Add your domain there when you deploy the client separately from the API.

**Client API base URL.** During development the client calls `/api` and the Vite proxy forwards it. To call the API directly, set `VITE_API_BASE_URL` in a `.env` file in `devcardresumewithreact.client`:

```
VITE_API_BASE_URL=http://localhost:5107/api
```

## Customising the content

The site content is seeded in code, so you can replace it without changing the front end:

- **Profile, projects, blog posts, services, resume, and testimonials:** edit `DevCardResumeWithReact.Server/Services/PortfolioDataService.cs`.
- **Navigation and portfolio filter labels:** edit `devcardresumewithreact.client/src/config/ui.js`.
- **Colour themes:** the stylesheets are in `devcardresumewithreact.client/public/assets/css/`. The colour swatches are defined in `src/components/ThemeSwitcher.jsx`.
- **Replacing the seeded data with a database:** implement `IPortfolioDataService` against your store and register it in `Program.cs`. The controllers do not need to change.

## Known limitations

- Contact messages are validated and logged, but not stored or emailed. Connect an email or storage service in `ContactController.cs` to receive them.
- The content is placeholder text from the template, and project images are sample images.
- Data is held in memory, so changes made at runtime are lost when the server restarts.
- Unknown `/api/...` paths fall through to the React app (`MapFallbackToFile`), so they return the HTML page instead of a 404. Add an API-only fallback in `Program.cs` if you need strict 404s.

## Troubleshooting

| Problem | Fix |
|---|---|
| Browser warns about the HTTPS certificate | Run `dotnet dev-certs https --trust`, then restart the browser |
| `Could not create certificate` when the client starts | Make sure the .NET SDK is installed and `dotnet` is on your PATH |
| Client shows "Could not load content" | Check that the API is running on port 5107 and that the proxy target matches it |
| Browser blocks API calls (CORS error) | Add the client's origin to `Cors:AllowedOrigins` in `appsettings.json` |
| Port already in use | Change the port in `launchSettings.json` and `SpaProxyServerUrl`, or stop the other process |
| `npm run dev` fails with a Node version error | Upgrade to Node.js 20.19 or later |

## Credits

The original design is the **DevCard** Bootstrap 5 template by 3rd Wave Media (https://themes.3rdwavemedia.com/). This project converts it into a full-stack application with an ASP.NET Core API and a React frontend.

## Theme Preview

The project theme and visual appearance are shown below:

![DevCard Resume Theme Preview](images/Theme.JPG)
