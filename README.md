# Avatar Classroom: Virtual Classroom with a Talking Avatar Tutor

A web application where a learner browses a training catalog, picks a course and follows a **live lesson with a talking avatar tutor** that teaches the topic and answers questions, by voice or by text chat.

Built on **ASP.NET Core (.NET 8)** with a layered architecture (**Controllers, Services, DAO / EF Core**, SQLite database) and powered by the **[Anam](https://anam.ai)** talking-avatar SDK.

The project was originally created as `g2soir2026` (a training catalog) and was then extended with the live avatar lesson feature. The user interface and the lesson content are in French.

## Features

- **Training catalog**: browse courses grouped by category, with description, price and duration.
- **Course details and enrollment**: view a course's modules and learning activities and enroll in it.
- **Live avatar lesson**: start a lesson in one click; an animated avatar teaches the selected course (or a specific lesson activity) in French. Two avatar personas are available (Said and Omar).
- **Voice interaction (push-to-talk)**: the microphone is muted by default; hold the talk button to speak to the avatar, which keeps echo from cutting off your speech.
- **Text chat**: as an alternative to the microphone, type a question and the avatar answers out loud.
- **Live transcript**: the whole exchange (your questions and the avatar's answers) is displayed in real time in a side panel.
- **Session logging**: every lesson started is saved in the `AiSessions` table (course, learner name, timestamp).
- **Cost-conscious configuration**: short system prompt, brief answers (2 sentences maximum), the GPT-4o-mini language model, course material truncated to 1500 characters, and a session length capped at 3 minutes by default.
- **Quizzes and exercises**: each course contains modules whose activities can be a lesson, an exercise, a quiz or an exam; quiz answers are scored and attempts are recorded.
- **Administration pages**: manage categories, courses, modules, activities, quiz questions, learners and enrollments.
- **REST API** documented with Swagger in development mode.

## How It Works

### Overall architecture

```
┌─────────────┐      ┌───────────────────────┐      ┌─────────────┐
│  Browser    │◄────►│  ASP.NET Core (.NET 8)│◄────►│  SQLite DB  │
│  (Razor +   │      │                       │      │ (courses,   │
│   Anam SDK) │      │  Controllers          │      │  sessions)  │
└──────┬──────┘      │  Services             │      └─────────────┘
       │             │  DAO (EF Core)        │
       │             └──────────┬────────────┘
       │                        │
       │                        ▼
       │             ┌──────────────────────┐
       └────────────►│   Anam API           │
         WebRTC      │  (avatar + voice +   │
         (video +    │   GPT-4o-mini)       │
          audio)     └──────────────────────┘
```

The application follows a classic **3-layer architecture**:

| Layer | Role | Files |
|--------|------|----------|
| **Controllers** | Handle HTTP requests (REST API + Razor Pages) | `AnamController`, `FormationController`, `CatalogueController`, etc. |
| **Services** | Generic business logic (CRUD) | `IServices<T>` → `VService<T>` |
| **DAO / Infra** | Data access through Entity Framework Core | `IDao<T>` → `DaoImpl<T>`, `MyContext` |

### Data model

```
Categorie (1) ──► (N) Formation (1) ──► (N) Module (1) ──► (N) Modalite
                          │                                      │
                          │                                      ├── Type: Lesson / Exercise / Quiz / Exam
                          │                                      ├── Content (learning material)
                          │                                      └── Questions (for quizzes / exams)
                          │
                          ├──► (N) Sessionf (training sessions)
                          └──► (N) AiSession (logged avatar lessons)
```

- **Formation**: a course with a title, description, learning content, price and duration.
- **Module**: a chapter within a course.
- **Modalite**: a learning activity within a module: a lesson, an exercise, a quiz or an exam. Each activity has its own content and can hold questions.
- **Question / Choix**: quiz or exam questions and their answer choices.
- **Apprenant / Inscription / Tentative**: learners, their enrollments and their quiz attempts.
- **AiSession**: records every avatar lesson started (which course, which learner, when).

### Lesson flow, step by step

```
Learner                     ASP.NET server               Anam API
   │                              │                           │
   │  1. Clicks "Start"           │                           │
   │  ──────────────────────────► │                           │
   │  POST /api/anam/session-token│                           │
   │  { formationId, avatarKey }  │                           │
   │                              │                           │
   │                              │  2. Builds the prompt     │
   │                              │     from the course       │
   │                              │     content               │
   │                              │                           │
   │                              │  3. Calls the Anam API    │
   │                              │  ──────────────────────►  │
   │                              │  POST /v1/auth/           │
   │                              │  session-token            │
   │                              │  (secret API key)         │
   │                              │                           │
   │                              │  4. Receives a token      │
   │                              │  ◄──────────────────────  │
   │                              │  { sessionToken: "..." }  │
   │                              │                           │
   │                              │  5. Saves an AiSession    │
   │                              │     in the database       │
   │                              │                           │
   │  6. Receives the token       │                           │
   │  ◄────────────────────────── │                           │
   │                              │                           │
   │  7. The Anam JS SDK connects │                           │
   │     over WebRTC              │                           │
   │  ──────────────────────────────────────────────────────► │
   │                              │                           │
   │  8. Avatar video + audio     │                           │
   │  ◄────────────────────────────────────────────────────── │
   │     streamed in real time    │                           │
```

1. **The learner clicks "Start the lesson"** on the `Lesson.cshtml` page. The browser sends `POST /api/anam/session-token` with the course ID and the chosen avatar.
2. **The server builds a teaching prompt** in French from the title, description and content of the course (or of the activity, if one is specified). The content is truncated to 1500 characters to limit the tokens used per conversation turn.
3. **The server calls the Anam API** (`POST /v1/auth/session-token`) with the avatar identity (`avatarId`, `avatarModel`, `voiceId`), the language model to use (GPT-4o-mini), the system prompt and the maximum session length.
4. **The Anam API returns a short-lived session token** (valid for a single session).
5. **The server records the session** in the `AiSessions` table for traceability.
6. **The token is sent back to the browser.**
7. **The Anam JavaScript SDK** (`@anam-ai/js-sdk`) uses the token to open a direct **WebRTC** connection with the Anam servers.
8. **The avatar appears** in a `<video>` element and starts speaking. The learner can interact by voice (push-to-talk) or by text.

## Tech Stack

- C# / ASP.NET Core 8 (Web API controllers + Razor Pages)
- Entity Framework Core 8 with SQLite
- Swashbuckle (Swagger / OpenAPI)
- Anam JavaScript SDK (`@anam-ai/js-sdk`) for the streaming avatar
- Docker (multi-stage build) and a Render blueprint (`render.yaml`) for deployment

## Project Structure

```
g2soir2026.sln
Dockerfile                       ← Multi-stage .NET 8 build
render.yaml                      ← Render deployment blueprint
g2soir2026/
├─ Controllers/
│   ├─ AnamController.cs         ← Avatar sessions (token + logging)
│   ├─ CatalogueController.cs    ← Catalog API (categories)
│   ├─ FormationController.cs    ← Course CRUD
│   ├─ ModuleController.cs       ← Module CRUD
│   ├─ ModaliteController.cs     ← Activity CRUD (lessons, exercises, quizzes)
│   ├─ ApprenantController.cs    ← Learner management
│   └─ InscriptionController.cs  ← Enrollment management
├─ Services/
│   ├─ IServices<T>              ← Generic interface (business contract)
│   └─ VService<T>               ← Generic implementation (CRUD)
├─ Infra/
│   ├─ IDao<T>                   ← Generic data access interface
│   ├─ DaoImpl<T>                ← EF Core implementation
│   └─ MyContext                 ← DbContext (database configuration + seed data)
├─ Models/                       ← Formation, Categorie, Module, Modalite, Question, Choix,
│                                  AiSession, Apprenant, Inscription, Tentative, Sessionf, ...
├─ Pages/
│   ├─ Index.cshtml              ← Home page (course catalog)
│   ├─ FormationDetail.cshtml    ← Course details (modules + activities, enrollment)
│   ├─ Lesson.cshtml             ← Lesson page (avatar video + chat + transcript)
│   ├─ Quiz.cshtml               ← Quiz page
│   ├─ Exercice.cshtml           ← Exercise page
│   ├─ Manage.cshtml             ← Course management
│   └─ Admin/                    ← Administration pages
├─ Migrations/                   ← EF Core migrations (schema history + seed data)
├─ wwwroot/                      ← Static files (CSS, JS)
├─ run-app.cmd                   ← Starts the app through the DLL (Windows)
└─ Program.cs                    ← Entry point: DI, EF Core, HttpClient, Swagger
```

## Getting Started

### Prerequisites

| Tool | Why |
|-------|----------|
| [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) | Build and run the project |
| `dotnet-ef` (`dotnet tool install --global dotnet-ef --version 8.*`) | Create or update the database manually (optional, migrations also run at start-up) |
| An **Anam API key** | Drives the avatar |

The database is SQLite (`avatartutor.db`); no separate database server is needed.

### Installation

All commands are run from the project folder:

```powershell
cd g2soir2026
```

#### 1. Configure the Anam API key (stored outside the repository with user-secrets)

```powershell
dotnet user-secrets set "Anam:ApiKey" "<your-anam-api-key>"
```

The key is stored in your local user-secrets store, never in the source code. The application returns a clear 503 error until it is configured.

#### 2. Create the database

```powershell
dotnet ef database update
```

The EF Core migrations create all the tables, and the built-in seed fills the catalog with sample courses. Migrations are also applied automatically when the application starts.

#### 3. Build and run

```powershell
dotnet build
dotnet run --launch-profile http
```

Then open `http://localhost:5291`, choose a course and click **Start the lesson**.

Swagger API documentation (development mode): `http://localhost:5291/swagger`

### Running when an antivirus blocks the `.exe`

Some antivirus products block the built `g2soir2026.exe`. Run the DLL directly through the .NET host instead, with the same result:

```powershell
dotnet build
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:ASPNETCORE_URLS = "http://localhost:5291"
dotnet bin\Debug\net8.0\g2soir2026.dll
```

Or simply double-click `g2soir2026\run-app.cmd`.

### Running with Docker

From the repository root:

```bash
docker build -t avatar-classroom .
docker run -p 8080:8080 -e PORT=8080 -e ANAM__ApiKey=<your-anam-api-key> avatar-classroom
```

When the `PORT` environment variable is set, the application listens on that port.

### Deploying to Render

`render.yaml` defines a free Docker web service. Create a Blueprint from the repository in Render, then set the `ANAM__ApiKey` secret in the dashboard. `ANAM__MaxSessionSeconds` defaults to `180`.

## Configuration

| Setting | Default | Description |
|-----------|--------|-------------|
| `Anam:ApiKey` | (required) | Your Anam API key (user-secrets locally, `ANAM__ApiKey` as an environment variable). |
| `Anam:MaxSessionSeconds` | `180` | Maximum length of an avatar session in seconds, which limits token usage. |
| `ConnectionStrings:DefaultConnection` | `Data Source=avatartutor.db` | SQLite connection string (`appsettings.json`). |

To change the maximum session length:

```powershell
dotnet user-secrets set "Anam:MaxSessionSeconds" "600"
```

## Usage

### Main API endpoints

| Method | Route | Description |
|---------|-------|-------------|
| `GET` | `/api/anam/avatars` | List the available avatars (key + name) |
| `POST` | `/api/anam/session-token` | Create a session token to start an avatar lesson |
| `GET`, `POST` | `/api/catalogue` | List or create categories |
| `GET`, `PUT`, `DELETE` | `/api/catalogue/{id}` | Read, update or delete a category |
| `GET`, `POST` | `/api/formation` | List or create courses |
| `GET`, `PUT`, `DELETE` | `/api/formation/{id}` | Read, update or delete a course |
| `GET`, `POST` | `/api/module` | List or create modules |
| `GET`, `POST` | `/api/modalite` | List or create activities |
| `GET`, `POST` | `/api/apprenant` | List or create learners |
| `GET`, `POST` | `/api/inscription` | List or create enrollments |

Modules, activities and learners also support `GET`, `PUT` and `DELETE` on `/{id}`; enrollments support `GET` and `DELETE` on `/{id}`. The full interactive documentation is available at `/swagger` in development mode.

## Notes

- **No authentication**: learners are anonymous (MVP scope).
- **SQLite database**: `avatartutor.db` is created automatically on first start; migrations and seed data run at start-up.
- **Deployment**: the application supports Render (or any PaaS) through the `$PORT` environment variable.
