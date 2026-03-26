# Auth System

This repository contains an authentication page exercise implemented with a .NET 8 backend and a React + Material UI frontend.

The solution includes separate registration and login screens, an authenticated dashboard, JWT-based access control, server-side refresh token validation, Swagger documentation, SQL Server persistence, and EF Core migrations.

## Project Scope

This implementation was designed to cover a complete authentication flow without relying on a ready-made authentication framework such as ASP.NET Identity.

The registration flow accepts email and password, validates the email format, enforces a minimum password length of 8 characters, and rejects duplicate email addresses.

The login flow validates credentials, issues an `access token` with a 15-minute expiration, issues a `refresh token` with a 7-day expiration, and returns both tokens to the client.

The refresh flow accepts the `refresh token` in the request body, validates that it exists and is still active, revokes the previous session token, and returns a renewed token pair.

The logout flow accepts the `refresh token` and revokes the persisted server-side session.

The authenticated profile flow reads the `access token` from the `Authorization` header and returns the current user's `id` and `email`, or an authentication error when the token is invalid.

## API Endpoints

- `POST /api/register`
  Creates a new account after validating email format, password length, and email uniqueness.
- `POST /api/login`
  Authenticates the user and returns an access token plus a refresh token.
- `POST /api/refresh`
  Validates the refresh token and returns a new token pair.
- `POST /api/logout`
  Revokes the stored refresh session.
- `GET /api/me`
  Returns the authenticated user's profile based on the bearer token.

## Architecture

### Backend

The backend is structured as a .NET 8 microservice with clear layer separation:

- `AuthService.Domain`
  Domain entities, value objects, and repository contracts.
- `AuthService.Application`
  Authentication use cases and service contracts.
- `AuthService.Infrastructure`
  SQL Server persistence, EF Core migrations, repositories, PBKDF2 password hashing, and JWT generation.
- `AuthService.Api`
  Controllers, Swagger, JWT Bearer authentication, and exception handling middleware.

The implementation follows:

- Clean Code
- Tactical DDD with `User` and `RefreshSession` aggregates
- SOLID
- Repository, Factory, and Dependency Injection patterns

### Frontend

The frontend is built with React, Vite, TypeScript, and Material UI.

Available screens:

- `/login`
- `/register`
- `/dashboard`

Implemented user flows:

- account registration
- login
- protected profile lookup through `/api/me`
- token refresh
- logout

## Security Decisions

- No ready-made authentication library such as ASP.NET Identity is used.
- Password hashing is implemented with native .NET capabilities through `Rfc2898DeriveBytes` and PBKDF2.
- The `access token` carries user claims such as `sub`, `email`, and `nameidentifier`.
- Refresh tokens are not stored in plain text. SQL Server stores only the SHA-256 hash.
- Refresh tokens are validated and revoked on the server during refresh and logout operations.

## Structure

```text
auth-system/
  backend/
    AuthSystem.sln
    AuthService.Api/
    AuthService.Application/
    AuthService.Domain/
    AuthService.Infrastructure/
  frontend/
    src/
    package.json
```

## Requirements

- .NET SDK 8 or later
- Node.js 20 or later
- npm 10 or later
- SQL Server LocalDB or another reachable SQL Server instance

## Running the Backend

```powershell
cd auth-system/backend
dotnet restore AuthSystem.sln
dotnet build AuthSystem.sln -c Release
dotnet run --project AuthService.Api
```

Swagger:

- `https://localhost:7069/swagger`
- `http://localhost:5149/swagger`

Notes:

- The SQL Server database is created automatically when the API starts, as long as the configured server is reachable.
- Default connection string:
  `Server=(localdb)\MSSQLLocalDB;Database=AuthSystemDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true`
- Migrations are versioned in `AuthService.Infrastructure/Persistence/Migrations`.

## Running the Frontend

```powershell
cd auth-system/frontend
Copy-Item .env.example .env -Force
npm install
npm run dev
```

Default frontend URL:

- `http://localhost:5173`

If the API runs on a different URL, update `VITE_API_BASE_URL` in the `.env` file.

Default development API URL:

- `https://localhost:7204/api`

## Database and Migrations

This project uses SQL Server with EF Core migrations.

To create a new migration:

```powershell
cd auth-system/backend
dotnet ef migrations add MigrationName --project AuthService.Infrastructure --startup-project AuthService.Api --output-dir Persistence/Migrations
```

To apply migrations manually:

```powershell
cd auth-system/backend
dotnet ef database update --project AuthService.Infrastructure --startup-project AuthService.Api
```

## Git

To publish the repository using the `main` branch:

```powershell
git init
git checkout -b main
git add .
git commit -m "feat: add auth system with .net microservice and mui frontend"
git remote add origin <REPOSITORY_URL>
git push -u origin main
```

If the repository already exists:

```powershell
git checkout main
git add .
git commit -m "feat: update auth system"
git push origin main
```

## Validation

The following commands were executed successfully:

- `dotnet build AuthSystem.sln -c Release`
- `npm run build`
