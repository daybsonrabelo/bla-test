# BLA Task Manager

Task management application built for the .NET technical exercise using .NET 10, Angular, and SQLite.

## Stack

- Backend: ASP.NET Core Web API on .NET 10
- Frontend: Angular 22
- Database: SQLite
- Architecture: Clean Architecture-inspired separation across Domain, Application, Infrastructure, API, and tests

## Features

- User login with JWT authentication
- Public and protected API endpoints
- User-scoped task management
- Task create, read, update, and delete flows
- Seeded demo user and tasks
- Unit-tested backend and frontend slices

## Project Structure

- `src/Bla.TaskManager.Domain`: core entities
- `src/Bla.TaskManager.Application`: use cases and contracts
- `src/Bla.TaskManager.Infrastructure`: persistence, security, and seed logic
- `src/Bla.TaskManager.Api`: HTTP API and application startup
- `tests/Bla.TaskManager.UnitTests`: backend unit tests
- `frontend`: Angular application

## Demo Credentials

- Email: `demo@bla.local`
- Password: `DemoPass123!`

The seeded user is created automatically when the API starts if it does not already exist.

## Running the Backend

From the repository root:

```bash
dotnet run --project src/Bla.TaskManager.Api
```

Default local URL:

- `http://localhost:5161`

## Running the Frontend

From the `frontend` folder:

```bash
npm install
npm start
```

Default local URL:

- `http://localhost:4200`

The Angular application is configured to call the API at `http://localhost:5161/api`.

## Tests

Backend tests:

```bash
dotnet test tests/Bla.TaskManager.UnitTests/Bla.TaskManager.UnitTests.csproj
```

Frontend tests:

```bash
cd frontend
npm test -- --watch=false
```

Frontend production build:

```bash
cd frontend
npm run build
```

## Notes

- SQLite is used as the local data store and the database file is created automatically on API startup.
- CORS is enabled for `http://localhost:4200` to support the Angular development server.
- A transitive SQLite package vulnerability warning is currently reported by NuGet in this environment and should be reviewed before production use.

## Documentation

- AI interaction summary: `docs/GENAI_INTERACTION_SUMMARY.md`
- User story: `docs/USER_STORY.md`