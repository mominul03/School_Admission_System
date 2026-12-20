# School Admission System

A school admission application built with ASP.NET Core, PostgreSQL, React, TypeScript, and Docker Compose.

## Requirements

Docker Desktop (or Docker Engine with the Compose plugin). No local .NET or Node.js installation is required to run the complete application.

## Run the complete application

1. Copy `.env.example` to `.env`.
2. Change `POSTGRES_PASSWORD` to a strong local password.
3. From the repository root, run:

   ```bash
   docker compose up --build
   ```

4. Open the frontend at **http://localhost:3000**.
5. The backend API is available at **http://localhost:8080** and its health endpoint is **http://localhost:8080/health**.

PostgreSQL data is stored in the `postgres_data` named volume and persists across container restarts. To stop the application, run `docker compose down`. Do not use `docker compose down -v` unless you intentionally want to delete the database volume and all stored admissions.

## Configuration

All settings are supplied through the root `.env` file:

| Variable | Purpose | Default |
|---|---|---|
| `POSTGRES_DB` | PostgreSQL database name | `school_admission` |
| `POSTGRES_USER` | PostgreSQL username | `schooladmin` |
| `POSTGRES_PASSWORD` | PostgreSQL password | Must be supplied |
| `HOLD_DURATION_SECONDS` | Reservation duration | `600` |
| `VITE_API_URL` | API base URL embedded in the frontend build | `http://localhost:8080` |

The backend database connection is injected through `ConnectionStrings__DefaultConnection`. The API listens on port 8080.

## Admission workflow

- The parent enters the student's registration identifier; there is no login requirement.
- The parent views class/shift capacity and requests a seat.
- A successful request creates a temporary `HELD` reservation.
- The parent can confirm (simulated payment) or cancel the reservation before expiry.
- Expired holds are released automatically and are excluded from occupied-seat totals.
- The student can view their application history using the same registration identifier.

## API endpoints

| Method | Endpoint | Purpose |
|---|---|---|
| POST | `/classes` | Create a class/shift |
| GET | `/classes` | List classes and seat counts |
| GET | `/classes/{classId}` | Get one class and seat counts |
| POST | `/classes/{classId}/holds` | Hold a seat (`X-Student-Id`) |
| GET | `/holds/{holdId}` | Get hold status |
| POST | `/holds/{holdId}/confirm` | Confirm admission (`X-Student-Id`) |
| DELETE | `/holds/{holdId}` | Cancel a hold (`X-Student-Id`) |
| GET | `/me/holds` | List a student's applications (`X-Student-Id`) |

All API request and response bodies use JSON.

## Tests

A dependency-free API smoke/concurrency test is provided at `tests/api_smoke_test.py`. Start the application first, then run:

```bash
python tests/api_smoke_test.py
```

The test creates an isolated one-seat class, sends concurrent reservation requests, verifies that no more than one request succeeds, and checks that confirmation is idempotent.

## Project structure

- `backend/SchoolAdmission.API/` — ASP.NET Core Web API and EF Core migrations
- `frontend/` — React + TypeScript + Vite application
- `docker-compose.yml` — PostgreSQL, backend, and frontend orchestration
- `ASSUMPTIONS.md` — decisions where the assignment leaves details open
- `AI_USAGE.md` — disclosure of AI assistance
