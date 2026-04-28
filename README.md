# CompLog

A full-stack blog platform built on the Microsoft stack, featuring user authentication, image uploads, threaded comments, search, pagination, and an admin dashboard. Deployed live at [complog.org](https://complog.org).

---

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Web Framework | ASP.NET Core MVC (.NET 10) |
| Language | C# |
| ORM | Entity Framework Core |
| Database | Microsoft SQL Server |
| Authentication | ASP.NET Core Identity |
| File Storage | Azure Blob Storage |
| Containerization | Docker |
| Cloud Hosting | Azure App Service |
| Container Registry | Azure Container Registry |

---

## Features

- **Full CRUD** on blog posts with multiple image uploads per post
- **User authentication** — register, login, logout with ASP.NET Core Identity
- **Role-based access control** — only post authors or admins can edit/delete content
- **Threaded comments** — users can comment and reply, with Author badge for post authors
- **Comment image attachments** — images supported on comments and replies
- **Like/unlike toggle** on posts
- **Search** — filter posts by title, content, or author
- **Pagination** — 6 posts per page
- **User profile pages** — view any user's posts and recent comments, edit your own bio
- **Admin dashboard** — platform stats, recent activity, and user management
- **Azure Blob Storage** — all uploaded images stored in the cloud

---

## Architecture

The app follows the **MVC (Model-View-Controller)** pattern:

- **Models** — C# classes defining data structure (`Post`, `Comment`, `AppUser`, `PostImage`, `PostLike`)
- **Controllers** — Handle HTTP requests, interact with the database via EF Core, pass data to views
- **Views** — Razor `.cshtml` templates that render HTML using model data

### Request lifecycle
```
Browser → ASP.NET Core Router → Controller → EF Core → SQL Server
                                     ↓
                               Razor View → HTML → Browser
```

---

## Project Structure

```
BlogApp/
├── Controllers/
│   ├── PostsController.cs       # CRUD for posts, likes
│   ├── CommentsController.cs    # Comments and replies
│   ├── AccountController.cs     # Register, login, logout
│   ├── ProfileController.cs     # User profile pages
│   ├── AdminController.cs       # Admin dashboard
│   └── HomeController.cs        # Redirects to posts feed
├── Models/
│   ├── Post.cs                  # Blog post model
│   ├── Comment.cs               # Comment/reply model
│   ├── PostImage.cs             # Post image model
│   ├── PostLike.cs              # Like model
│   ├── AppUser.cs               # Extended Identity user
│   ├── AppDbContext.cs          # EF Core database context
│   ├── AccountViewModels.cs     # Register/login view models
│   ├── CommentViewModel.cs      # Comment form view model
│   └── ProfileViewModel.cs      # Profile page view model
├── Services/
│   └── BlobService.cs           # Azure Blob Storage integration
├── Views/
│   ├── Posts/                   # Index, Details, Create, Edit, Delete
│   ├── Comments/                # Handled inline in Posts/Details
│   ├── Account/                 # Register, Login
│   ├── Profile/                 # Index, Edit
│   ├── Admin/                   # Dashboard
│   └── Shared/
│       └── _Layout.cshtml       # Global layout and navbar
├── wwwroot/
│   └── css/site.css             # Global styles (Lora + Inter, cream palette)
├── Migrations/                  # EF Core database migrations
├── Dockerfile                   # Multi-stage Docker build
├── docker-compose.yml           # Local Docker orchestration
└── appsettings.json             # App configuration (no secrets)
```

---

## Local Development Setup

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (optional)

### 1. Clone the repository
```bash
git clone https://github.com/YourUsername/BlogApp.git
cd BlogApp
```

### 2. Set up user secrets
```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost\\SQLEXPRESS;Database=BlogAppDb;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet user-secrets set "AzureStorage:ConnectionString" "your-azure-storage-connection-string"
dotnet user-secrets set "AzureStorage:ContainerName" "blog-images"
```

### 3. Apply database migrations
```bash
dotnet ef database update
```

### 4. Run the app
```bash
dotnet watch run
```

Visit `http://localhost:5120`

### Running with Docker
```bash
docker-compose up --build
```

Visit `http://localhost:5050`

---

## Deployment

The app is containerized and deployed to Azure App Service.

### To deploy an update:
```bash
# Build and push new image
docker build --platform linux/amd64 -t complogregistry.azurecr.io/blogapp:latest .
docker push complogregistry.azurecr.io/blogapp:latest

# Restart App Service in Azure Portal to pull latest image
```

Database migrations are applied automatically on startup via `db.Database.Migrate()` in `Program.cs`.

---

## Environment Variables (Production)

| Variable | Description |
|----------|-------------|
| `ConnectionStrings__DefaultConnection` | Azure SQL Database connection string |
| `AzureStorage__ConnectionString` | Azure Blob Storage connection string |
| `AzureStorage__ContainerName` | Blob container name (`blog-images`) |
| `ASPNETCORE_ENVIRONMENT` | Set to `Production` |

---

## Security

- Passwords hashed by ASP.NET Core Identity — never stored plain text
- Sensitive config managed via .NET user secrets (local) and Azure environment variables (production)
- Anti-forgery tokens on all forms (CSRF protection)
- Server-side authorization — `[Authorize]` attributes enforce access control regardless of UI state
- HTTPS enforced at the App Service level
- No secrets committed to version control

---

## License

MIT
