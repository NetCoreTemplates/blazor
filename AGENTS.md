# AGENTS.md

This file provides guidance to AI Agents when working with code in this repository.

## Project Overview

A .NET 10 Blazor App with ServiceStack APIs, interactive server rendering, Tailwind CSS and ASP.NET Core Identity. OrmLite is used for application data. Entity Framework is only for ASP.NET Core Identity tables.

## Skills

Read the skill for the task before starting it, even if your tools don't load skills automatically:

| Task | Skill |
|---|---|
| Add or change database tables, migrations, CRUD or query APIs | [autoquery](.claude/skills/autoquery/SKILL.md) |
| Create, protect, call or test any other API | [servicestack-api](.claude/skills/servicestack-api/SKILL.md) |
| Send emails, or run slow, retryable or scheduled work | [servicestack-jobs](.claude/skills/servicestack-jobs/SKILL.md) |
| Accept, store and serve uploaded files | [servicestack-uploads](.claude/skills/servicestack-uploads/SKILL.md) |
| Load or save data, forms, grids and auth in Blazor | [servicestack-blazor](.claude/skills/servicestack-blazor/SKILL.md) |

## Rules

- Use Request DTOs with `ApiAsync()` in components, which returns errors in `api.Error` instead of throwing
- Use AutoQuery for CRUD and queries. Only write a Service for what it can't do
- APIs without an auth attribute, like `[ValidateHasRole]`, are public
- Never edit a migration that others may have run. Add a new one

## Common Commands

```bash
cd MyApp && npm install                # Install the Tailwind CLI and JS dependencies
cd MyApp && dotnet watch               # Start the App at https://localhost:5001
cd MyApp && npm run ui:dev             # Rebuild Tailwind CSS when files change
cd MyApp && npm run migrate            # Run new migrations (OrmLite and EF Core)
cd MyApp && npm run revert:last        # Revert the last OrmLite migration, deleting its data
dotnet test MyApp.Tests                # Tests
```

- New Tailwind classes only work after rebuilding the CSS with `npm run ui:dev` or `npm run ui:build`
- If .NET can't configure HTTPS, run `dotnet dev-certs https`

## Project Structure

- `MyApp/Components/Pages/`: Blazor pages
- `MyApp/Components/Shared/`: Shared Blazor components
- `MyApp/Configure.*.cs`: App configuration, one file per feature
- `MyApp/Migrations/`: OrmLite migrations, and EF Core migrations for Identity
- `MyApp.ServiceModel/`: C# data models and Request/Response DTOs
- `MyApp.ServiceInterface/`: Service implementations

## Development Users

Created with a new database, all with the password `p@55wOrd`:

| User | Roles |
|---|---|
| `admin@email.com` | Admin, Manager, Employee |
| `manager@email.com` | Manager, Employee |
| `employee@email.com` | Employee |
| `test@email.com` | None |
