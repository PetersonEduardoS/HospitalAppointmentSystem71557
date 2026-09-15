[![.NET Tests](https://github.com/PetersonEduardoS/HospitalAppointmentSystem71557/actions/workflows/dotnet-tests.yml/badge.svg)](https://github.com/PetersonEduardoS/HospitalAppointmentSystem71557/actions/workflows/dotnet-tests.yml)

Hospital Appointment System
Module Title: Back-end Web Development
Module Code: BSC30924
Author: Peterson Eduardo Sampaio Silva - 71557
The Hospital Appointment System is a full-stack web application that enables patients to easily and securely book medical appointments. Doctors and administrators have separate dashboards to manage appointments, users, and prescriptions. The system features robust authentication, role-based access control, and automated email notifications.
GitHub Repository: Hospital Appointment System (71557)- https://github.com/PetersonEduardoS/HospitalAppointmentSystem71557
________________________________________
Main Features
Authentication & Profiles
•	JWT authentication with ASP.NET Identity.
•	Three distinct roles:
o	Patient: Schedule, view, and cancel appointments.
o	Doctor: View schedules, manage patients, and issue prescriptions.
o	Admin: Manage doctors, patients, and appointments.
Appointment Scheduling
•	Booking protected against scheduling conflicts.
•	Cancellations allowed up to 48 hours before the scheduled time.
•	Automatic email notifications for booking and cancellation.
Search & Filtering
•	Patients can search for doctors by name and specialty.
•	Doctors can easily view their patient list.
Email Notifications
•	Implemented with MailKit/MimeKit (SMTP).
•	Automatic appointment confirmations for patients and doctors.
________________________________________
Technologies Used
Backend
•	.NET 8.0 (C#)
•	ASP.NET Core Web API
•	Entity Framework Core (SQLite / SQL Server)
•	ASP.NET Identity (JWT)
•	MailKit/MimeKit (SMTP)
Frontend
•	React + TypeScript
•	Vite
•	Tailwind CSS
•	Zustand (global state management)
•	Axios (secure HTTP requests)
Docker
•	Docker Compose with:
o	ASP.NET Core API
o	SQL Server 2022
o	RabbitMQ (integration pending)
________________________________________
Project Structure
HospitalAppointmentSystem
├── backend (ASP.NET Core Web API)
│   ├── Controllers
│   ├── Data (EF Core & DbSeeder using Bogus)
│   ├── Models
│   ├── DTOs
│   ├── Services (Email via MailKit)
│   ├── appsettings.json
│   └── Program.cs
│
├── frontend (React + Vite)
│   ├── components (Layout, Sidebar, ProtectedRoute)
│   ├── pages (Dashboard, Login, Register, BookAppointment, FindDoctors, PatientsPage, ManageBookings, PrescriptionsPage)
│   ├── routes (React Router)
│   ├── services (Axios with JWT interceptors)
│   └── store (Zustand for authentication state)
│
└── docker
    ├── Dockerfile
    └── docker-compose.yml (SQL Server, RabbitMQ, Backend)
________________________________________
How to Run Locally
Backend
cd backend/Hospital.API
dotnet restore
dotnet run
Access Swagger at: https://localhost:5010/swagger
Frontend
cd frontend/hospital-ui
npm install
npm run dev
Access via: http://localhost:5173
________________________________________
How to Run with Docker
cd docker
docker-compose up --build
Services available:
•	Backend API: http://localhost:5000
•	SQL Server: Default port 1433
•	RabbitMQ Management: http://localhost:15672
________________________________________
Main API Endpoints
Authentication
•	POST /api/Auth/register-patient
•	POST /api/Auth/register-doctor
•	POST /api/Auth/login
Appointments
•	GET /api/Appointments
•	POST /api/Appointments
•	DELETE /api/Appointments/cancel/{id}
•	GET /api/Appointments/upcoming
Doctors & Patients
•	GET /api/Doctors
•	GET /api/Patients (Doctors only)
________________________________________
Completed and Pending Tasks
Completed
•	ASP.NET Core 8 Web API backend
•	SQL Server (Docker) and SQLite (Local)
•	JWT Authentication with Microsoft Identity
•	Automatic seed with 1000 patients (Bogus)
•	React Frontend with TypeScript and Tailwind CSS
•	Global state management with Zustand
•	Secure HTTP requests with Axios
•	Appointment scheduling and conflict management
•	Appointment cancellations with 48-hour restriction
•	Automatic email notifications via MailKit
•	Separate dashboards for Patients, Doctors, and Admins
•	Doctor search and filtering
•	Docker Compose setup (SQL Server, RabbitMQ)
•	Unit tests (xUnit + Moq) covering appointment scheduling, cancellations, status updates, doctor management, and prescriptions
Pending
•	RabbitMQ integration for asynchronous notifications
•	Full prescription management by doctors
•	Database schema diagram
•	Demonstration video for assessment
________________________________________
Original Specification Requirements Met
•	Backend API using C# .NET Core (8.0)
•	Authentication with Microsoft Identity (JWT)
•	Frontend with React, Vite, and Tailwind CSS
•	Database seeded with 1000 fake patients (Bogus)
•	Search, filtering, and appointment scheduling with conflict checks
•	Automatic email notifications via SMTP (MailKit)
________________________________________
License
This project is licensed under the MIT License.
