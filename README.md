# Avatar Classroom — Classe Virtuelle avec Tuteur IA

Une application web où un étudiant parcourt un catalogue de formations, choisit un cours et suit une **leçon en direct avec un tuteur avatar IA** qui enseigne le sujet et répond à ses questions — par la voix ou par chat texte.

Construite sur **ASP.NET Core .NET 8** (architecture en couches : **Controllers → Services → DAO / EF Core**, base SQLite) et propulsée par le SDK d'avatar parlant **[Anam AI](https://anam.ai)**.

> Projet initialement créé sous le nom `g2soir2026` (catalogue de formations), étendu avec une fonctionnalité de leçon en direct pilotée par un avatar IA.

---

## Fonctionnalités

- 📚 **Catalogue de formations** — Parcourir les formations disponibles, organisées par catégories, avec description, prix et durée.
- 🎓 **Leçon en direct avec avatar IA** — Démarrer une leçon en un clic : un avatar animé (Anam « Cara ») enseigne le cours choisi en français.
- 🎤 **Interaction vocale (push-to-talk)** — Le micro est coupé par défaut ; maintenez le bouton 🎤 pour parler à l'avatar, ce qui évite que l'écho coupe votre parole.
- ⌨️ **Chat texte** — Alternative au micro : tapez votre question, l'avatar répond oralement.
- 📝 **Transcription en direct** — Tout l'échange (vos questions et les réponses de l'avatar) est affiché en temps réel dans un panneau latéral.
- 📊 **Journalisation des sessions** — Chaque leçon démarrée est enregistrée dans la table `AiSessions` (formation, nom de l'étudiant, horodatage).
- 💰 **Optimisé en tokens** — Prompt système court, réponses brèves (2 phrases max), modèle GPT-4o-mini (le moins cher), et durée de session plafonnée à 3 minutes par défaut.
- 📝 **Quiz et exercices** — Chaque formation peut contenir des modules avec des modalités de type Cours, Exercice, Quiz ou Examen.
- 🛠️ **Interface d'administration** — Gestion des formations, modules et modalités via des pages dédiées.

---

## Comment ça marche

### Architecture globale

```
┌─────────────┐      ┌──────────────────────┐      ┌─────────────┐
│  Navigateur │◄────►│  ASP.NET Core (.NET 8)│◄────►│  SQLite DB  │
│  (Razor +   │      │                      │      │ (formations,│
│   Anam SDK) │      │  Controllers         │      │  sessions…) │
└──────┬──────┘      │  Services            │      └─────────────┘
       │             │  DAO (EF Core)       │
       │             └──────────┬───────────┘
       │                        │
       │                        ▼
       │             ┌──────────────────────┐
       └────────────►│   API Anam AI        │
         WebRTC      │  (avatar + voix +    │
         (vidéo +    │   LLM GPT-4o-mini)   │
          audio)     └──────────────────────┘
```

L'application suit une **architecture 3 couches** classique :

| Couche | Rôle | Fichiers |
|--------|------|----------|
| **Controllers** | Reçoivent les requêtes HTTP (API REST + pages Razor) | `AnamController`, `FormationController`, `CatalogueController`, etc. |
| **Services** | Logique métier générique (CRUD) | `IServices<T>` → `VService<T>` |
| **DAO / Infra** | Accès aux données via Entity Framework Core | `IDao<T>` → `DaoImpl<T>`, `MyContext` |

### Modèle de données

```
Categorie (1) ──► (N) Formation (1) ──► (N) Module (1) ──► (N) Modalite
                          │                                      │
                          │                                      ├── Type : Cours / Exercice / Quiz / Examen
                          │                                      ├── Contenu (support pédagogique)
                          │                                      └── Questions (pour Quiz / Examen)
                          │
                          ├──► (N) Sessionf (sessions de formation)
                          └──► (N) AiSession (sessions IA journalisées)
```

- **Formation** : un cours avec titre, description, contenu pédagogique, prix et durée.
- **Module** : un chapitre au sein d'une formation (ex: « Module 1 — Introduction »).
- **Modalite** : une unité pédagogique au sein d'un module — peut être un Cours, un Exercice, un Quiz ou un Examen. Chaque modalité a son propre contenu et peut contenir des questions.
- **AiSession** : trace chaque leçon IA démarrée (quelle formation, quel étudiant, quand).

### Flux d'une leçon IA — étape par étape

```
Étudiant                    Serveur ASP.NET              API Anam AI
   │                              │                           │
   │  1. Clique "Démarrer"        │                           │
   │  ──────────────────────────► │                           │
   │  POST /api/anam/session-token│                           │
   │  { formationId, avatarKey }  │                           │
   │                              │                           │
   │                              │  2. Construit le prompt   │
   │                              │     à partir du contenu   │
   │                              │     de la formation       │
   │                              │                           │
   │                              │  3. Appelle l'API Anam    │
   │                              │  ──────────────────────► │
   │                              │  POST /v1/auth/session-   │
   │                              │  token (clé API secrète)  │
   │                              │                           │
   │                              │  4. Reçoit un token       │
   │                              │  ◄────────────────────── │
   │                              │  { sessionToken: "..." }  │
   │                              │                           │
   │                              │  5. Enregistre une        │
   │                              │     AiSession en BDD      │
   │                              │                           │
   │  6. Reçoit le token          │                           │
   │  ◄────────────────────────── │                           │
   │                              │                           │
   │  7. Le SDK Anam JS se        │                           │
   │     connecte en WebRTC       │                           │
   │  ──────────────────────────────────────────────────────► │
   │                              │                           │
   │  8. Avatar vidéo + audio     │                           │
   │  ◄────────────────────────────────────────────────────── │
   │     en streaming temps réel  │                           │
```

**Détail de chaque étape :**

1. **L'étudiant clique « Démarrer la leçon »** sur la page `Lesson.cshtml`. Le navigateur envoie une requête `POST /api/anam/session-token` avec l'ID de la formation et l'avatar choisi.

2. **Le serveur construit un prompt pédagogique** en français à partir du titre, de la description et du contenu de la formation (ou de la modalité si elle est précisée). Le contenu est tronqué à 1500 caractères pour limiter les tokens par tour de conversation.

3. **Le serveur appelle l'API Anam** (`POST https://api.anam.ai/v1/auth/session-token`) en envoyant :
   - L'identité de l'avatar (`avatarId`, `avatarModel`, `voiceId`)
   - Le modèle LLM à utiliser (GPT-4o-mini)
   - Le prompt système (« Tu es Said, un tuteur qui enseigne… »)
   - La durée maximale de la session

4. **L'API Anam renvoie un token de session** éphémère (valable pour une seule session).

5. **Le serveur enregistre la session** dans la table `AiSessions` pour traçabilité.

6. **Le token est renvoyé au navigateur.**

7. **Le SDK JavaScript Anam** (`@anam-ai/js-sdk`) utilise ce token pour établir une connexion **WebRTC** directe avec les serveurs Anam.

8. **L'avatar apparaît en vidéo** dans un élément `<video>` et commence à parler. L'étudiant peut interagir par la voix (push-to-talk) ou par texte.

---

## Prérequis

| Outil | Pourquoi |
|-------|----------|
| [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) | Compiler et exécuter le projet |
| `dotnet-ef` (`dotnet tool install --global dotnet-ef --version 8.*`) | Créer/mettre à jour la base de données |
| Une **clé API Anam** — inscription gratuite sur [lab.anam.ai](https://lab.anam.ai) → [Clés API](https://lab.anam.ai/api-keys) | Pilote l'avatar IA |

> **Note :** La base de données est SQLite (`avatartutor.db`), aucun serveur SQL séparé n'est nécessaire.

---

## Installation

Toutes les commandes s'exécutent depuis le dossier du projet :

```powershell
cd g2soir2026
```

### 1. Configurer la clé API Anam (stockée hors du dépôt via user-secrets)

```powershell
dotnet user-secrets set "Anam:ApiKey" "<votre-clé-api-anam>"
```

> La clé est stockée dans `%APPDATA%\Microsoft\UserSecrets\...\secrets.json`, **jamais** dans le code source. L'application renvoie une erreur 503 claire tant qu'elle n'est pas configurée.

### 2. Créer la base de données

```powershell
dotnet ef database update
```

> Les migrations EF Core créent toutes les tables nécessaires. Le seed intégré remplit le catalogue avec des formations de démonstration.

### 3. Compiler et lancer

```powershell
dotnet build
dotnet run --launch-profile http
```

Ouvrez ensuite **http://localhost:5291** — choisissez une formation et cliquez sur **Démarrer la leçon**.

Documentation API Swagger : **http://localhost:5291/swagger**

---

## Lancement quand l'antivirus bloque le `.exe` (ex : Kaspersky)

Certains antivirus bloquent le fichier `g2soir2026.exe` généré. Exécutez la DLL directement via le host .NET — même résultat :

```powershell
dotnet build
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:ASPNETCORE_URLS = "http://localhost:5291"
dotnet bin\Debug\net8.0\g2soir2026.dll
```

Ou double-cliquez simplement sur **`g2soir2026\run-app.cmd`**.

---

## Configuration

| Paramètre | Défaut | Description |
|-----------|--------|-------------|
| `Anam:ApiKey` | *(obligatoire)* | Votre clé API Anam (via user-secrets). |
| `Anam:MaxSessionSeconds` | `180` | Durée maximale d'une session avatar (en secondes) — limite la consommation de tokens. |

Pour modifier la durée maximale :

```powershell
dotnet user-secrets set "Anam:MaxSessionSeconds" "600"
```

---

## Structure du projet

```
g2soir2026.sln
g2soir2026/
├─ Controllers/
│   ├─ AnamController.cs         ← Gestion des sessions avatar (token + journalisation)
│   ├─ CatalogueController.cs    ← API catalogue (formations par catégorie)
│   ├─ FormationController.cs    ← CRUD formations
│   ├─ ModuleController.cs       ← CRUD modules
│   ├─ ModaliteController.cs     ← CRUD modalités (cours, exercices, quiz)
│   ├─ ApprenantController.cs    ← Gestion des apprenants
│   └─ InscriptionController.cs  ← Gestion des inscriptions
│
├─ Services/
│   ├─ IServices<T>              ← Interface générique (contrat métier)
│   └─ VService<T>               ← Implémentation générique (CRUD)
│
├─ Infra/
│   ├─ IDao<T>                   ← Interface générique d'accès aux données
│   ├─ DaoImpl<T>                ← Implémentation via EF Core
│   └─ MyContext                 ← DbContext (config BDD + seed de données)
│
├─ Models/
│   ├─ Formation.cs              ← Cours (titre, description, contenu, prix, durée)
│   ├─ Categorie.cs              ← Catégorie de formations
│   ├─ Module.cs                 ← Chapitre d'une formation
│   ├─ Modalite.cs               ← Unité pédagogique (Cours/Exercice/Quiz/Examen)
│   ├─ Question.cs               ← Question de quiz/examen
│   ├─ AiSession.cs              ← Session IA journalisée
│   ├─ Apprenant.cs              ← Profil étudiant
│   ├─ Inscription.cs            ← Inscription à une formation
│   └─ Sessionf.cs               ← Session de formation
│
├─ Pages/
│   ├─ Index.cshtml              ← Page d'accueil (catalogue de formations)
│   ├─ FormationDetail.cshtml    ← Détail d'une formation (modules + modalités)
│   ├─ Lesson.cshtml             ← Page de leçon (avatar vidéo + chat + transcription)
│   ├─ Quiz.cshtml               ← Interface de quiz
│   ├─ Exercice.cshtml           ← Interface d'exercice
│   ├─ Manage.cshtml             ← Gestion / administration
│   └─ Admin/                    ← Pages d'administration
│
├─ Migrations/                   ← Migrations EF Core (historique du schéma BDD)
├─ wwwroot/                      ← Fichiers statiques (CSS, JS, images)
└─ Program.cs                    ← Point d'entrée : DI, EF Core, HttpClient, Swagger
```

---

## Endpoints API principaux

| Méthode | Route | Description |
|---------|-------|-------------|
| `GET` | `/api/anam/avatars` | Liste les avatars disponibles (clé + nom) |
| `POST` | `/api/anam/session-token` | Crée un token de session pour démarrer une leçon IA |
| `GET` | `/api/catalogue` | Liste les formations groupées par catégorie |
| `GET` | `/api/formation` | Liste toutes les formations |
| `GET` | `/api/formation/{id}` | Détail d'une formation |
| `GET` | `/api/module` | Liste tous les modules |
| `GET` | `/api/modalite` | Liste toutes les modalités |

> Documentation interactive complète disponible sur `/swagger` en mode développement.

---

## Notes

- **Pas d'authentification** — Les étudiants sont anonymes (scope MVP).
- **Base SQLite** — Le fichier `avatartutor.db` est créé automatiquement au premier lancement. Les migrations et le seed s'exécutent au démarrage.
- **Déploiement** — Le projet supporte le déploiement sur Render (ou tout PaaS) via la variable d'environnement `$PORT`.
