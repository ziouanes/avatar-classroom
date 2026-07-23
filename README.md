# AvatarTutor

An MVP web app where a student picks a course ("formation") and takes a **live lesson from an AI avatar tutor** that teaches the topic and answers questions — by voice or by text chat.

Built on an ASP.NET Core **.NET 8** Web API (layered: **Controllers → Services → DAO / EF Core**, SQL Server) and driven by the **[Anam AI](https://anam.ai)** talking-avatar SDK.

> Originally scaffolded as the `g2soir2026` formation-catalog API; extended with an AI-avatar lesson feature.

---

## Features

- Browse seeded formations and start a lesson in one click.
- Live **AI avatar** (Anam "Cara") that teaches the selected course in French.
- **Voice** interaction with **push-to-talk** (mic muted until you hold the button — avoids echo cutting your speech off).
- **Text chat** fallback — type a question, the avatar answers by voice.
- **Live transcript** of both sides, so you can see exactly what the avatar heard.
- Every started lesson is logged to an `AiSessions` table.
- Token-conscious by design: short system prompt, brief answers, GPT-4o-mini, and a 3-minute session cap (configurable).

---

## Prerequisites

| Tool | Why |
|------|-----|
| [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) | build & run |
| SQL Server **LocalDB** (ships with Visual Studio) *or* any SQL Server | database |
| `dotnet-ef` tool (`dotnet tool install --global dotnet-ef --version 8.*`) | create the DB |
| An **Anam API key** — free signup at [lab.anam.ai](https://lab.anam.ai) → [API keys](https://lab.anam.ai/api-keys) | drives the avatar |

---

## Setup

All commands run from the inner project folder:

```powershell
cd g2soir2026
```

### 1. Configure the Anam API key (kept out of the repo via user-secrets)

```powershell
dotnet user-secrets set "Anam:ApiKey" "<your-anam-api-key>"
```

> The key is stored in `%APPDATA%\Microsoft\UserSecrets\...\secrets.json`, **never** in the project. The app returns a clear 503 until it's set.

### 2. Create the database

```powershell
dotnet ef database update
```

### 3. Build & run

```powershell
dotnet build
dotnet run --launch-profile http
```

Then open **http://localhost:5291** — pick a formation and click **Start Lesson**.
Swagger API docs: **http://localhost:5291/swagger**

---

## Running when antivirus blocks the `.exe` (e.g. Kaspersky)

Some antivirus software blocks the generated `g2soir2026.exe`. Run the DLL directly through the trusted .NET host instead — same result:

```powershell
dotnet build
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:ASPNETCORE_URLS = "http://localhost:5291"
dotnet bin\Debug\net8.0\g2soir2026.dll
```

Or just double-click **`g2soir2026\run-app.cmd`**.

---

## Configuration knobs

| Setting | Default | Meaning |
|---------|---------|---------|
| `Anam:ApiKey` | *(required)* | Your Anam API key (user-secrets). |
| `Anam:MaxSessionSeconds` | `180` | Hard cap on avatar session length — limits token spend. |

Set the cap with: `dotnet user-secrets set "Anam:MaxSessionSeconds" "600"`

---

## Project structure

```
g2soir2026.sln
g2soir2026/
├─ Controllers/   CatalogueController, FormationController, AnamController (token + logging)
├─ Services/      IServices<T> + VService<T>        (generic business layer)
├─ Infra/         IDao<T> + DaoImpl<T>, MyContext   (generic data access, EF Core)
├─ Models/        Categorie, Formation, Sessionf, User, AiSession
├─ Pages/         Index (formation list), Lesson (avatar + chat + transcript)
├─ Migrations/    EF Core migrations
└─ Program.cs     DI wiring, EF Core, HttpClient, Swagger
```

## How the avatar integration works

1. Browser calls `POST /api/anam/session-token` with a `formationId`.
2. `AnamController` builds a French teaching prompt from the formation, calls Anam's `/v1/auth/session-token` (server-side, with the secret key), logs an `AiSession`, and returns an ephemeral token.
3. The browser (`Lesson.cshtml`) hands the token to the Anam JS SDK, which streams the live avatar over WebRTC into a `<video>` element.

---

## Notes

- `anam-mcp-main/` (reference material for the Anam MCP server) is intentionally excluded from this repo.
- MVP scope: no authentication, no DTO layer — students are anonymous.
