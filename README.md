# Aqarmap: Real Estate & Apartment Rental Portal

A full-stack rental portal with an ASP.NET Core Web API backend and a React single-page frontend. The two are separate projects that communicate only through RESTful JSON requests, with JWT authentication and a PostgreSQL database.

## Features

**Guest**
- Register and log in
- Browse properties, view details and read reviews
- Search and filter by city, neighborhood, price, bedrooms and status, with backend pagination

**Client**
- Save and remove favorites
- Book, track and cancel viewing appointments
- Review a property (1 to 5 stars) after a confirmed viewing

**Admin**
- Create, edit and delete properties, with image upload
- Change property status (Available / Rented)
- Confirm or cancel viewing requests
- View statistics, occupancy rate and Property Insights
- Export appointments to CSV

## Tech Stack and Packages

| Layer | Technology | Purpose |
|---|---|---|
| Backend | ASP.NET Core Web API (C#) | Controllers, services, dependency injection |
| ORM | Entity Framework Core (Code-First) | Models and migrations |
| Database | Npgsql.EntityFrameworkCore.PostgreSQL 9.0.4 | PostgreSQL provider |
| Migrations | Microsoft.EntityFrameworkCore.Tools 9.0.4 | Migration tooling |
| Authentication | JWT Bearer | Tokens and role-based access |
| Frontend | React, Vite, react-router-dom, Axios | UI, routing and API calls |
| Styling | Bootstrap and CSS | Layout and theme |

## Database

Five tables: `Users`, `Properties`, `Favorites`, `ViewingAppointments` and `Reviews`.

![ERD](docs/Aqarmap_ERD.png)

## Getting Started

You need the .NET SDK, Node.js and PostgreSQL.

### Backend

Set your own values in `AqarmapApi/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=AqarmapDb;Username=postgres;Password=YOUR_PASSWORD"
  },
  "Jwt": {
    "Key": "YOUR_LONG_RANDOM_SECRET_AT_LEAST_32_CHARACTERS",
    "Issuer": "AqarmapApi",
    "Audience": "AqarmapClient",
    "ExpireMinutes": 1440
  }
}
```

Then run:

```bash
dotnet tool install --global dotnet-ef   # only if not installed
cd AqarmapApi
dotnet ef database update
dotnet run
```

The API runs at `http://localhost:5000`.

### Frontend

```bash
cd aqarmap-frontend
npm install
npm run dev
```

The app runs at `http://localhost:5173` (or `5174` if 5173 is busy). Both are allowed by the backend CORS policy. The API address is set in `src/services/api.js`.

### Admin Account

New accounts are Clients. To create an admin, register an account, change its `Role` in the `Users` table to the Admin value defined in the `UserRole` enum, then log in again.

## Main API Endpoints

| Method and path | Access |
|---|---|
| `POST /api/auth/register`, `POST /api/auth/login` | Public |
| `GET /api/properties`, `GET /api/properties/{id}` | Public |
| `GET /api/reviews/property/{propertyId}` | Public |
| `POST /api/reviews` | Logged in |
| `GET, POST /api/favorites`, `DELETE /api/favorites/{propertyId}` | Logged in |
| `POST /api/appointments`, `GET /api/appointments/my` | Logged in |
| `PATCH /api/appointments/{id}/cancel` | Logged in |
| `GET /api/admin/stats` | Admin |
| `GET, POST /api/admin/properties` | Admin |
| `GET, PUT, DELETE /api/admin/properties/{id}` | Admin |
| `PATCH /api/admin/properties/{id}/status` | Admin |
| `GET /api/admin/appointments`, `PATCH /api/admin/appointments/{id}/status` | Admin |
| `GET /api/admin/insights?sortBy=favorites\|requests\|rating` | Admin |

## Team

| Member | Responsibilities |
|---|---|
| Hagar Tareq | Project setup, database, JWT authentication, favorites |
| Shahd Ahmed | Catalog, search, property details, appointments, reviews |
| Rawan Selim | Admin dashboard, image upload, statistics, documentation |
