# Hospital Appointment System

[![.NET Tests](https://github.com/PetersonEduardoS/HospitalAppointmentSystem71557/actions/workflows/dotnet-tests.yml/badge.svg)](https://github.com/PetersonEduardoS/HospitalAppointmentSystem71557/actions/workflows/dotnet-tests.yml)

A full-stack web application where patients book medical appointments online, doctors manage their schedules and prescriptions, and administrators manage users and bookings.

Built with an **ASP.NET Core 8 Web API** back end and a **React + TypeScript** front end. Originally developed for the Back-end Web Development module of my BSc in Computing, then extended with unit tests, CI and configuration hardening.

## Features

**Authentication and roles**
- JWT authentication with ASP.NET Core Identity
- Three roles with separate dashboards and protected routes:
  - **Patient**: book, view and cancel appointments
  - **Doctor**: view schedule, see patient list, issue prescriptions (medication, dosage, instructions)
  - **Admin**: manage doctors, patients and all bookings

**Appointments**
- Booking protected against scheduling conflicts
- Cancellation allowed up to 48 hours before the appointment
- Email notifications on booking (MailKit/SMTP), optional and non-blocking: a failed email never breaks a booking

**Search and data**
- Patients search doctors by name and specialty
- Database seeded with 1,000 realistic fake patients (Bogus)
- EF Core migrations applied automatically on startup

## Tech Stack

| Layer | Technologies |
|---|---|
| Back end | C#, .NET 8, ASP.NET Core Web API, Entity Framework Core, SQLite, ASP.NET Core Identity, JWT, MailKit, Swagger |
| Front end | React, TypeScript, Vite, Tailwind CSS, Zustand, Axios, React Router |
| Tests | xUnit, Moq, EF Core InMemory |
| DevOps | GitHub Actions (CI on every push and PR), Docker |

## Project Structure

```
HospitalAppointmentSystem71557
├── backend
│   ├── Hospital.API        # Web API: Controllers, Models, DTOs, Data (DbContext, seeder), Services (email)
│   └── Hospital.Tests      # xUnit + Moq unit tests
├── frontend
│   └── hospital-ui         # React + TypeScript + Vite
├── docker                  # Dockerfile and docker-compose for the API
└── .github/workflows       # CI pipeline (build + tests)
```

## Running Locally

**Prerequisites:** .NET 8 SDK and Node.js 18+

### Back end

```bash
cd backend/Hospital.API
dotnet run
```

Swagger UI: https://localhost:5010/swagger

The SQLite database is created and migrated automatically on first run. In the Development environment a demo admin is seeded (`admin@hospital.com` / `Admin123!`, see `appsettings.Development.json`).

### Front end

```bash
cd frontend/hospital-ui
npm install
npm run dev
```

App: http://localhost:5173

### Tests

```bash
dotnet test backend/Hospital.Tests
```

## Configuration and Secrets

No real credentials are stored in this repository. `appsettings.json` only contains empty placeholders; the values in `appsettings.Development.json` are for the local demo only.

To use your own values, set them with [.NET user-secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) (or environment variables):

```bash
cd backend/Hospital.API
dotnet user-secrets set "Jwt:Key" "<a random string of at least 32 characters>"
dotnet user-secrets set "SeedAdmin:Email" "admin@example.com"
dotnet user-secrets set "SeedAdmin:Password" "<strong password>"
```

Email notifications are disabled by default. To enable them:

```bash
dotnet user-secrets set "EmailSettings:Enabled" "true"
dotnet user-secrets set "EmailSettings:SenderEmail" "<your email>"
dotnet user-secrets set "EmailSettings:Username" "<smtp username>"
dotnet user-secrets set "EmailSettings:Password" "<smtp app password>"
```

## Running with Docker

```bash
cd docker
docker compose up --build
```

The API runs at http://localhost:5000 with the SQLite database stored in a Docker volume.

## Main API Endpoints

| Method | Endpoint | Access |
|---|---|---|
| POST | `/api/Auth/register-patient` | Public |
| POST | `/api/Auth/login` | Public |
| POST | `/api/Auth/register-doctor` | Public (doctor sign-up) |
| POST | `/api/Auth/register-admin` | Admin |
| GET | `/api/Appointments` | Authenticated user's appointments |
| POST | `/api/Appointments` | Patient |
| DELETE | `/api/Appointments/cancel/{id}` | Patient |
| GET | `/api/Appointments/upcoming` | Authenticated |
| GET | `/api/Appointments/all` | Admin, Doctor |
| GET | `/api/Doctors` | Authenticated |
| GET | `/api/Patients` | Doctor |
| POST | `/api/Prescriptions` | Doctor |

The full, interactive list is available in Swagger.

## Roadmap

- Asynchronous email notifications with a message queue (RabbitMQ)
- Integration tests for the API endpoints
- Database schema diagram

## Author

**Peterson Eduardo Sampaio Silva**
[LinkedIn](https://www.linkedin.com/in/peterson-eduardo-silva) · [GitHub](https://github.com/PetersonEduardoS)

## License

This project is licensed under the MIT License.
