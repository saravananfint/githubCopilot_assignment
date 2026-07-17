# Local setup notes for new developers

This repository targets .NET 10. The required SDK is defined in the repository root file `global.json` as version `10.0.0`.

## Required .NET SDK

Install the .NET 10 SDK before you start.

Verify your installation with:

```powershell
dotnet --list-sdks
```

If you see an error such as "A compatible .NET SDK was not found", install the matching SDK version or update the SDK selection in your local environment.

## Restore, build, and test

From the repository root:

```powershell
dotnet restore eShopOnWeb.slnx
dotnet build eShopOnWeb.slnx
dotnet test eShopOnWeb.slnx
```

If you want to run a single test project instead of the full solution:

```powershell
dotnet test tests/UnitTests/UnitTests.csproj
dotnet test tests/IntegrationTests/IntegrationTests.csproj
```

## Run the application locally

The Web app and the Public API both need to run for the full experience. The admin experience depends on both services being available.

### 1. Start the Public API

```powershell
cd src/PublicApi
dotnet run
```

### 2. Start the Web app in a second terminal

```powershell
cd src/Web
dotnet run --launch-profile https
```

Then browse to:

- `https://localhost:5001/` for the storefront
- `https://localhost:5001/admin` for the Blazor admin experience

> If you are using Visual Studio, you can also configure multiple startup projects so both the Web app and Public API start together.

## Database and configuration notes

By default, the app expects a SQL Server database. For a quick local smoke test, you can switch to an in-memory database by adding the following to the Web app settings:

```json
{
  "UseOnlyInMemoryDatabase": true
}
```

If you want to use SQL Server instead, make sure your connection strings are set correctly before running the app.

## Common setup issues

- SDK not found: install .NET 10 SDK and confirm `dotnet --list-sdks` shows `10.0.x`.
- Build fails because the app is still running: stop the running Web or API process before rebuilding, especially on Windows where file locks are common.
- Admin pages do not work: make sure both the Public API and the Web app are running.
- Login or data does not appear: the first run seeds sample data; if you are using SQL Server, verify your database connection and migrations.
- HTTPS issues: use the `https` launch profile for the Web app as shown above.

## Demo accounts

The app seeds demo accounts for local development. Common accounts include:

- `demouser@microsoft.com` / `Pass@word1`
- `productmgr@microsoft.com` / `Pass@word1`
- `admin@microsoft.com` / `Pass@word1`
