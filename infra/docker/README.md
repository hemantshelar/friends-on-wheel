# Container image build (Phase II)

Build from repository root:

```bash
docker build -f infra/docker/Dockerfile.api -t fow-api --build-arg PROJECT=src/Services/Identity/FriendsOnWheel.Identity.Api .
```

Each microservice uses the same multi-stage Dockerfile pattern with `PROJECT` build arg pointing to the `.csproj` path.
