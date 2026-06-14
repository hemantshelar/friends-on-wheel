# Friends on Wheel

A bicycle club collaboration platform built with .NET 10, Blazor Interactive Server, .NET Aspire microservices, EF Core Code First, and Microsoft Agent Framework.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- Google OAuth credentials (Web application client)
- OpenAI API key (for agent chat)
- Mailjet keys (optional — emails log to console when empty)

## Quick start

### 1. Start SQL Server

```powershell
docker compose -f docker/docker-compose.yml up -d
```

Wait until the container is healthy (`docker ps`).

### 2. Configure User Secrets

Copy values from [`src/user-secrets.template.json`](src/user-secrets.template.json) into **Manage User Secrets** for `FriendsOnWheel.AppHost` (or any host project — they share `UserSecretsId` `a1b2c3d4-e5f6-7890-abcd-ef1234567890`).

Required keys:

| Key | Description |
|-----|-------------|
| `ConnectionStrings:friendsdb` | Docker SQL connection string |
| `Jwt:SigningKey` | Min 32 characters (dev only) |
| `Authentication:Google:ClientId` | Google OAuth client ID |
| `Authentication:Google:ClientSecret` | Google OAuth secret |
| `Governance:AdminEmails:0` | Your admin email |
| `Chat:ApiKey` | OpenAI API key |

```powershell
dotnet user-secrets set "ConnectionStrings:friendsdb" "Server=localhost,1433;Database=friendsdb;User Id=sa;Password=DevPassword123!;TrustServerCertificate=True;Encrypt=False" --project src/FriendsOnWheel.AppHost
```

### 3. Apply database migrations

```powershell
dotnet ef database update --project src/Shared/FriendsOnWheel.Persistence --startup-project src/FriendsOnWheel.Migrator
```

Or:

```powershell
dotnet run --project src/FriendsOnWheel.Migrator
```

### 4. Run the application

```powershell
dotnet run --project src/FriendsOnWheel.AppHost
```

Open the Aspire dashboard and launch the **web** resource.

## Architecture

| Service | Responsibility |
|---------|----------------|
| **Web** | Blazor Interactive Server UI (standard + agentic modes) |
| **Gateway** | YARP reverse proxy (`/api/*`) |
| **Identity** | Google OAuth, JWT issuance |
| **Users** | Membership approval, user management |
| **Events** | Event CRUD, invitations |
| **Notifications** | Email abstractions + Mailjet adapter |
| **Agent** | Natural language queries (Microsoft Agent Framework) |

## Local smoke test

- [ ] Google sign-in works
- [ ] New user sees pending approval page
- [ ] Admin can approve users at `/admin/users`
- [ ] Admin can create events at `/admin/events`
- [ ] Approved user sees events at `/events`
- [ ] Agent answers queries at `/agent`

## Troubleshooting

| Issue | Fix |
|-------|-----|
| SQL connection failed | Ensure Docker SQL is running on port 1433 |
| Google OAuth redirect mismatch | Add callback URLs from Aspire dashboard to Google Console |
| JWT validation errors | Ensure same `Jwt:SigningKey` across all services via shared User Secrets |
| Agent errors | Verify `Chat:ApiKey` and OpenAI model name |
| Emails not sent | Expected when `Mailjet:ApiKey` is empty — check Notifications console logs |

## Phase II — Azure

Azure deployment (Bicep, Container Apps, Entra passwordless SQL, GitHub Actions) is documented in [`infra/README.md`](infra/README.md).
