# HospitalManager

A web application to manage the specialties, doctors and patients of a single medical center.

It is a portfolio project, built step by step with a REST API and a web client. All the data is made up.

## Features

- **Specialties:** create, edit, search and delete. Names are unique, and a specialty assigned to a doctor cannot be deleted
- **Doctors:** each one can have several specialties. They can be filtered by specialty, and are disabled instead of deleted
- **Patients:** emergency contact, blood type and allergies. The allergy status tells apart "no allergies" from "unknown"
- Validation and clear error messages in every endpoint
- English and Spanish UI (i18n) with type-safe translation keys

The API covers the three modules. The web client covers specialties so far.

## Built with

| Part | Technologies |
| --- | --- |
| API (`api/`) | .NET 10, ASP.NET Core Minimal APIs, Entity Framework Core |
| Database | SQL Server |
| Web (`web/`) | Angular 22, TypeScript, CSS |

## How to run

You need the .NET 10 SDK, SQL Server Express and a Node.js version supported by Angular 22.

```bash
git clone https://github.com/wosiest/HospitalManager.git
cd HospitalManager
```

**1. API**

```bash
cd api
dotnet tool install --global dotnet-ef --version 10.*
dotnet ef database update
dotnet run
```

It runs on `http://localhost:5244`. The connection string is in `Program.cs` and expects a local instance named `SQLEXPRESS`.

**2. Web**, in another terminal:

```bash
cd web
npm install
npm start
```

Open `http://localhost:4200`.

## Endpoints

| Method | Route | Description |
| --- | --- | --- |
| GET | `/specialties` | List all specialties |
| GET | `/specialties/{id}` | Get a specialty by id |
| POST | `/specialties` | Create a specialty |
| PUT | `/specialties/{id}` | Update a specialty |
| DELETE | `/specialties/{id}` | Delete a specialty that is not in use |
| GET | `/doctors` | List active doctors |
| GET | `/doctors/{id}` | Get a doctor by id |
| POST | `/doctors` | Create a doctor |
| PUT | `/doctors/{id}` | Update a doctor |
| PATCH | `/doctors/{id}/disable` | Disable a doctor |
| PATCH | `/doctors/{id}/enable` | Enable a doctor |
| GET | `/patients` | List active patients |
| GET | `/patients/{id}` | Get a patient by id |
| POST | `/patients` | Create a patient |
| PUT | `/patients/{id}` | Update a patient |
| PATCH | `/patients/{id}/disable` | Disable a patient |
| PATCH | `/patients/{id}/enable` | Enable a patient |

Optional filters: `?includeInactive=true` for doctors and patients, and `?specialtyId=1` for doctors.

The files in `api/Requests` have an example of each request, including the ones that must fail. They work with the REST Client extension for VS Code.

## Design decisions

- **Unknown is not the same as none.** A patient may arrive unconscious, so the allergy status is `Unknown`, `No` or `Yes`, and never assumed
- **Doctors and patients are disabled, not deleted,** to keep their history
- **Unique indexes back up the validation.** Two requests at the same time could both pass a check in the code, but not in the database

## Next steps

- Web pages for doctors and patients
- Users and roles
- Appointments and medical exams
- Automated tests
- Error messages in both languages