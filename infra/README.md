# Azure deployment (Phase II)

Phase II provisions Azure resources after local development is verified.

## Resources

| Resource | Purpose |
|----------|---------|
| Azure SQL Database | Production database (Entra-only auth) |
| Azure Container Apps | Host microservices + Gateway + Web |
| Azure Key Vault | Secrets (Google, JWT, Mailjet, OpenAI) |
| Azure Container Registry | Container images |
| User-assigned Managed Identities | Passwordless SQL access from Container Apps |
| App Registration + GitHub OIDC | CI/CD migration pipeline (no client secret) |

## Deploy

```bash
az deployment sub create \
  --location australiaeast \
  --template-file infra/bicep/main.bicep \
  --parameters infra/bicep/main.parameters.json
```

## GitHub Actions

- `ci.yml` — build and test on every PR
- `cd.yml` — OIDC login, apply EF migrations, deploy Container Apps (on merge to `main`)

## Connection strings (production)

```
Server=tcp:{server}.database.windows.net,1433;Database=friendsdb;Encrypt=True;Authentication=Active Directory Managed Identity;
```

Migrations use `Authentication=Active Directory Default` via GitHub OIDC federated credential.
