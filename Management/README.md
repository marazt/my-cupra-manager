# TODO

## EF Core Migrations

### Add Migration

```bash
dotnet ef migrations add MIGRATION_NAME --project Persistence --startup-project App
```

### Apply Migration

```bash
dotnet ef database update --project Persistence --startup-project App
```
