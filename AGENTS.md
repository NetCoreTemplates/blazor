# AGENTS.md

This file provides guidance to AI Agents when working with code in this repository.

## Project Overview

A .NET 10 Blazor App with ServiceStack APIs, interactive server rendering, Tailwind CSS and ASP.NET Core Identity. OrmLite is used for application data. Entity Framework is only for ASP.NET Core Identity tables.

## Skills

<!-- sync:skills -->
Read the skill for the task before starting it, even if your tools don't load skills automatically:

| Task | Skill |
|---|---|
| Add or change database tables, migrations, CRUD or query APIs | [autoquery](.claude/skills/autoquery/SKILL.md) |
| Create, protect, call or test any other API | [servicestack-api](.claude/skills/servicestack-api/SKILL.md) |
| Send emails, or run slow, retryable or scheduled work | [servicestack-jobs](.claude/skills/servicestack-jobs/SKILL.md) |
| Accept, store and serve uploaded files | [servicestack-uploads](.claude/skills/servicestack-uploads/SKILL.md) |
<!-- /sync:skills -->

For the UI:

- Load or save data, forms, grids and auth in Blazor: [servicestack-blazor](.claude/skills/servicestack-blazor/SKILL.md)

## Rules

- Use Request DTOs with `ApiAsync()` in components, which returns errors in `api.Error` instead of throwing
<!-- sync:rules -->
- APIs without an auth attribute, like `[ValidateHasRole]`, are public
- Use OrmLite for application data. Entity Framework is only for Identity tables
<!-- /sync:rules -->
<!-- sync:rules-autoquery -->
- Use AutoQuery for CRUD and queries. Only write a Service for what it can't do
- Never edit a migration that others may have run. Add a new one
<!-- /sync:rules-autoquery -->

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

<!-- sync:run-app -->
### Running the App

`dotnet watch` is for developers. AI Agents should run the App in the background from the `MyApp` folder with `dotnet run`, as stopping `dotnet watch` can leave the App running:

```bash
dotnet run > /tmp/myapp.log 2>&1 &
until curl -ksfo /dev/null https://localhost:5001/up || ! kill -0 $!; do sleep 1; done    # Wait until it's ready
```

- If it stops instead, check the log for errors
- Stop it and run it again after changing C# code. New APIs return a 404 until the App is restarted, even with hot reload
- If port 5001 is already in use, the user may be running the App. Ask before stopping it
- Stop the App when you're finished
<!-- /sync:run-app -->

## Development Workflow

<!-- sync:workflow -->
1. Start the App, see [Running the App](#running-the-app)
2. Change the C# DTOs, Services or migrations
3. Run any new migrations, then restart the App, which also updates generated DTOs
4. Change the UI
<!-- /sync:workflow -->
5. Before finishing, run `dotnet test MyApp.Tests`. If you changed Tailwind classes, also run `npm run ui:build` in `MyApp`

<!-- sync:tests -->
Backend tests for real features should follow [BookingsTests.cs](MyApp.Tests/BookingsTests.cs), which runs the whole App in-memory with a new database. Test that users without access are refused.
<!-- /sync:tests -->

<!-- sync:users -->
### Development users

Created with an empty database, all with the password `p@55wOrd`:

| User | Roles |
|---|---|
| `admin@email.com` | Admin, Manager, Employee |
| `manager@email.com` | Manager, Employee |
| `employee@email.com` | Employee |
| `test@email.com` | None |

To call a protected API with `curl`, see Verify in the [servicestack-api](.claude/skills/servicestack-api/SKILL.md) skill.
<!-- /sync:users -->

## Project Structure

- `MyApp/Components/Pages/`: Blazor pages
- `MyApp/Components/Shared/`: Shared Blazor components
- `MyApp/Configure.*.cs`: App configuration, one file per feature
- `MyApp/Migrations/`: OrmLite migrations, and EF Core migrations for Identity
- `MyApp.ServiceModel/`: C# data models and Request/Response DTOs
- `MyApp.ServiceInterface/`: Service implementations
