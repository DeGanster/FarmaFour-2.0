# 01-upgrade-farmafour: Upgrade Farmafour to .NET 10

Upgrade the single project in the solution from net6.0 to net10.0. This covers the full upgrade in one atomic pass: SDK/global.json prerequisites, TFM change, EF Core package updates, and the one behavioral API fix flagged in the assessment.

Before starting, verify that the .NET 10 SDK is installed and check whether a `global.json` file exists at the repo root — if so, update it to a compatible .NET 10 SDK version. Then update `TargetFramework` in `Farmafour.csproj` from `net6.0` to `net10.0`. Update both EF Core packages: `Microsoft.EntityFrameworkCore.SqlServer` and `Microsoft.EntityFrameworkCore.Tools` from 6.0.36 to 10.0.9. The assessment flagged a behavioral change in `app.UseExceptionHandler("/Error")` at `Program.cs` line 30 (rule Api.0003); review the .NET 10 breaking change for this API and apply the appropriate fix. After all changes, restore dependencies, build the solution, and fix any remaining compilation errors.

**Done when**: `Farmafour.csproj` targets `net10.0`; both EF Core packages reference version 10.0.9; `UseExceptionHandler` is updated to the .NET 10-compatible form; the solution builds with 0 errors and 0 warnings; `global.json` (if present) is compatible with .NET 10 SDK.
