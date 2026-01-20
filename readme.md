Kanban project to pass a university course

# Generating migrations

In the backend solution directory use:

```
dotnet ef migrations add <MIGRATION NAME> --project .\Infrastructure\Infrastructure.csproj --startup-project .\Api\Api.csproj --output-dir .\Persistence\Migrations
```
