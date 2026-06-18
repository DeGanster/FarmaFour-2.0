# .NET Version Upgrade Plan

### Selected Strategy
**All-At-Once** — All projects upgraded simultaneously in a single operation.
**Rationale**: 1 project on net6.0. Straightforward TFM bump with EF Core package updates and one behavioral API fix. No dependency graph to manage.

## Overview

**Target**: Upgrade Farmafour.csproj from net6.0 to net10.0
**Scope**: Small solution, 1 Blazor/AspNetCore project

## Tasks

### 01-upgrade-farmafour: Upgrade Farmafour to .NET 10

Upgrade the single project in the solution from net6.0 to net10.0. This covers the full upgrade in one atomic pass: SDK/global.json prerequisites, TFM change, EF Core package updates, and the one behavioral API fix flagged in the assessment.

Before starting, verify that the .NET 10 SDK is installed and check whether a `global.json` file exists at the repo root — if so, update it to a compatible .NET 10 SDK version. Then update `TargetFramework` in `Farmafour.csproj` from `net6.0` to `net10.0`. Update both EF Core packages: `Microsoft.EntityFrameworkCore.SqlServer` and `Microsoft.EntityFrameworkCore.Tools` from 6.0.36 to 10.0.9. The assessment flagged a behavioral change in `app.UseExceptionHandler("/Error")` at `Program.cs` line 30 (rule Api.0003); review the .NET 10 breaking change for this API and apply the appropriate fix. After all changes, restore dependencies, build the solution, and fix any remaining compilation errors.

**Done when**: `Farmafour.csproj` targets `net10.0`; both EF Core packages reference version 10.0.9; `UseExceptionHandler` is updated to the .NET 10-compatible form; the solution builds with 0 errors and 0 warnings; `global.json` (if present) is compatible with .NET 10 SDK.

---

### 02-final-validation: Validate upgraded solution

Run the full validation suite on the upgraded solution to confirm correctness end-to-end. Build the entire solution in Release configuration and verify there are no errors or warnings. Run all automated tests in the solution; if no test project is found, document that finding. Confirm that EF Core tooling works correctly (e.g., `dotnet ef` commands are functional). Document any deferred recommendations (e.g., nullable reference types, C# language version modernization) as follow-up suggestions for the user.

**Done when**: Solution builds in Release with 0 errors and 0 warnings; all existing tests pass (or absence of tests is documented); EF Core tools are functional; a commit is made on branch `upgrade-dotnet-10` with all changes.
