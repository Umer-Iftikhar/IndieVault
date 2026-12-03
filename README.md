# IndieVault
 
A role-based indie game discovery, upload and recommendation platform built on ASP.NET Core 10 MVC.
 
IndieVault is a discovery and distribution hub for independent game developers and players. Developers publish and manage their games; players browse, wishlist, download and review them; admins curate the catalogue. Built for **SEL-311 Software Construction** (Bahria University, BSE-5 Morning) and as a **Visual Programming (CSC 313)** lab project.
 
---
 
## Screenshots
 
Captured from the running app (`develop` branch), covering all three roles.
 
**Player**
 
![Browse Indie Games](docs/screenshots/01-browse-home.jpg)
![Catalogue grid with filters](docs/screenshots/02-catalogue-grid.jpg)
![Game details page](docs/screenshots/03-game-details.jpg)
![AI-powered recommendations](docs/screenshots/05-ai-recommendations.jpg)
 
**Game Developer**
 
![My Games](docs/screenshots/06-my-games.jpg)
![Upload Game form](docs/screenshots/07-upload-game.jpg)
![Developer profile](docs/screenshots/08-developer-profile.jpg)
 
**Admin**
 
![Admin Dashboard](docs/screenshots/04-admin-dashboard.jpg)
![Feature/Unfeature Games toggle](docs/screenshots/09-admin-feature-toggle.jpg)
 
## Features
 
- **Three roles:** Player, Game Developer, Admin — each with distinct permissions
- **Players:** browse/filter/sort the catalogue, wishlist games, record downloads, rate and review, get AI-assisted recommendations
- **Developers:** upload games with cover art and screenshots, edit/delete their own titles, view per-game stats, public profile enriched with live GitHub data (repos, stars, top languages)
- **Admins:** manage the catalogue and genres, feature/unfeature games, view site-wide stats, trigger a RAWG catalogue sync
- AI-assisted game recommendations via Google Gemini, with per-user rate limiting
- Admin-triggered catalogue sync from the [RAWG Video Games Database](https://rawg.io/apidocs), with rate limiting
- In-memory caching and cancellation-token propagation through controllers → services → repositories
- Structured logging (Serilog), global exception handling, custom error pages
## Architecture
 
- **ASP.NET Core 10 MVC**, three authenticated roles via ASP.NET Core Identity
- **Layered design:** Controllers → Services → Repositories
- **Data access split by responsibility:**
  - **Writes** — EF Core 9 + Pomelo MySQL
  - **Reads** — Dapper + stored procedures (multi-filter browse/search, admin stats, recommendations)
  - Both sides sit behind unchanged repository interfaces, composed by per-entity facade repositories
- **Admin functionality** isolated under an MVC Area (`Areas/Admin`)
- 12 entities normalized to 3NF (Game, Genre, Platform, Review, Wishlist, DownloadHistory, Recommendation, and more)
## Tech Stack
 
| Layer | Technology |
| --- | --- |
| Framework | ASP.NET Core 10 MVC |
| Database | MySQL (Pomelo.EntityFrameworkCore.MySql) |
| ORM / Data access | EF Core 9 (writes), Dapper + stored procedures (reads) |
| Auth | ASP.NET Core Identity |
| AI | Google Gemini |
| External data | RAWG Video Games Database API, GitHub API |
| Logging | Serilog |
| Testing | xUnit, Moq, in-memory database |
 
## Getting Started
 
### Prerequisites
 
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- MySQL Server (8.0+)
- `dotnet-ef` tool: `dotnet tool install --global dotnet-ef`
### 1. Clone and restore
 
```bash
git clone https://github.com/Umer-Iftikhar/IndieVault.git
cd IndieVault/IndieVault
dotnet restore
```
 
### 2. Configure secrets
 
From inside the `IndieVault` project folder:
 
```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=IndieVault;User=root;Password=<your-password>;"
dotnet user-secrets set "RawgApi:Key" "<your-rawg-api-key>"
dotnet user-secrets set "Gemini:ApiKey" "<your-gemini-api-key>"
```
 
- Get a free RAWG API key at [rawg.io/apidocs](https://rawg.io/apidocs)
- Get a free Gemini API key at [aistudio.google.com](https://aistudio.google.com/)
### 3. Apply migrations and stored procedures
 
```bash
dotnet ef database update
```
 
The repository's stored procedures (under `Database/StoredProcedures/`) also need to be applied to the database for the Dapper-based read paths to work — run `AllProcedures.sql` against your MySQL instance.
 
### 4. Run
 
```bash
dotnet run
```
 
### 5. Run tests
 
```bash
cd ../IndieVault.Tests
dotnet test
```
 
## Project Structure
 
```
IndieVault/
├── IndieVault/                 # Main web application
│   ├── Areas/Admin/             # Admin-only controllers and views
│   ├── Controllers/
│   ├── Services/                # Business logic (Implementations/Interfaces)
│   ├── Repositories/             # Read (Dapper) and Write (EF Core) split, behind facade interfaces
│   ├── Models/
│   ├── Extensions/               # Rate limiting, etc.
│   └── Database/StoredProcedures/
├── IndieVault.Tests/            # xUnit test suite
└── Progress_Log.md               # Weekly progress log (per course Git requirements)
```
 
## Testing
 
275 automated tests (245 `[Fact]` + 30 `[Theory]`) across controllers, services, repositories, middleware, and extensions.
 
## Git Workflow
 
Feature branches → pull request → review → merge into `develop`. `main` and `develop` are protected branches. See `Progress_Log.md` for the weekly development log.
 
## License
 
MIT — see [LICENSE](LICENSE).
 