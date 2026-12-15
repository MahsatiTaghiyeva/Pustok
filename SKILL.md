---
name: efcoredbupdate
description: Create Entity Framework Core migrations and apply database schema updates after model changes in .NET projects.
---

# EF Core database updates

Use this skill when a user asks to create an EF Core migration, update a database after entity or model changes, or troubleshoot that workflow.

## Workflow

1. Inspect the solution and project files to identify the target `DbContext`, migrations assembly, provider, target framework, and startup project. Check existing migrations and project guidance before running EF commands.
2. Build the startup project to catch model and configuration errors before generating a migration. Do not edit generated migration files unless the generated operations need correction; preserve the project's migration conventions.
3. Add the migration with a concise name describing the schema change. Use explicit `--project`, `--startup-project`, and `--context` arguments when the solution has multiple projects or contexts. For example:

   ```bash
   dotnet ef migrations add AddBookSummary \
     --project path/to/DataProject.csproj \
     --startup-project path/to/WebProject.csproj \
     --context AppDbContext
   ```

4. Review the generated migration and model snapshot. Confirm the operations match the requested model changes and do not unintentionally drop or rewrite data. Correct the model or migration before applying if they do not.
5. Apply the migration to the configured development database when the user requests a database update. Use the same project, startup project, and context arguments as migration creation:

   ```bash
   dotnet ef database update \
     --project path/to/DataProject.csproj \
     --startup-project path/to/WebProject.csproj \
     --context AppDbContext
   ```

6. Report the migration name, database target/environment if known, and command/build outcome. If EF tooling is unavailable, explain the specific issue and give the appropriate command; do not silently install tools or packages.

## Database safety

- Determine the configured environment and connection target before applying migrations. Never apply a local development migration to production or another shared database based on assumption.
- If the target is production or shared, prepare and review the migration and SQL script first. Applying it requires clear user authorization for that target.
- For changes that can remove or transform data, call out the specific impact and use a safe data migration plan rather than relying on destructive schema operations.
- Never print connection strings, credentials, or secrets in command output or reports.
