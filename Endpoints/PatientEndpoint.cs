using HospitalManager.Data;
using HospitalManager.Dtos;
using HospitalManager.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManager.Endpoints;

public static class PatientEndpoint
{
    public static void MapPatientEndpoints(this WebApplication app)
    {
        // List all patients
        app.MapGet("/patients", (AppDbContext db, bool includeInactive = false) =>
        {
            return db
                .Patients.Where(p => includeInactive || p.IsActive)
                .OrderBy(d => d.LastName).ThenBy(d => d.FirstName)
                .ToList()
                .Select(PatientResponse.From);
        });

        // Get a patient by id
        app.MapGet("/patients/{id}", (AppDbContext db, int id) =>
        {
            var patient = db.Patients.FirstOrDefault(p => p.Id == id);

            if (patient == null)
                return Results.NotFound();

            return Results.Ok(PatientResponse.From(patient));
        });

        // Create a new patient
        app.MapPost("/patients", (AppDbContext db, PatientRequest request) =>
        {
            var allergies = (request.Allergies ?? [])
                .Where(a => !string.IsNullOrWhiteSpace(a))
                .Select(a => a.Trim())
                .ToList();

            if (request.AllergyStatus == AllergyStatus.Yes && allergies.Count == 0)
                return Results.BadRequest(
                    "Add at least one allergy, or change the status to 'No' or 'Unknown'."
                );

            if (request.AllergyStatus != AllergyStatus.Yes && allergies.Count >= 1)
                return Results.BadRequest("Allergies can only be listed when the status is 'Yes'.");

            var patient = new Patient
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                NationalId = request.NationalId.Trim(),
                BirthDate = request.BirthDate!.Value,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                City = request.City,
                RegistrationDate = DateTime.Now,
                BloodType = request.BloodType,
                AllergyStatus = request.AllergyStatus!.Value,
                Allergies = allergies,
                EmergencyContactName = request.EmergencyContactName?.Trim(),
                EmergencyContactPhone = request.EmergencyContactPhone?.Trim(),
            };

            db.Patients.Add(patient);

            try
            {
                db.SaveChanges();
                return Results.Created($"/patients/{patient.Id}", PatientResponse.From(patient));
            }
            catch (DbUpdateException)
            {
                return Results.Conflict("A patient with the same National ID already exists.");
            }
        });

        // Update an existing patient
        app.MapPut("/patients/{id}", (AppDbContext db, int id, PatientRequest request) =>
        {
            var patient = db.Patients.FirstOrDefault(p => p.Id == id);

            if (patient == null)
                return Results.NotFound();

            var allergies = (request.Allergies ?? [])
                .Where(a => !string.IsNullOrWhiteSpace(a))
                .Select(a => a.Trim())
                .ToList();

            if (request.AllergyStatus == AllergyStatus.Yes && allergies.Count == 0)
                return Results.BadRequest(
                    "Add at least one allergy, or change the status to 'No' or 'Unknown'."
                );

            if (request.AllergyStatus != AllergyStatus.Yes && allergies.Count >= 1)
                return Results.BadRequest("Allergies can only be listed when the status is 'Yes'.");

            patient.FirstName = request.FirstName.Trim();
            patient.LastName = request.LastName.Trim();
            patient.NationalId = request.NationalId.Trim();
            patient.BirthDate = request.BirthDate!.Value;
            patient.Email = request.Email;
            patient.PhoneNumber = request.PhoneNumber;
            patient.City = request.City;
            patient.BloodType = request.BloodType;
            patient.AllergyStatus = request.AllergyStatus!.Value;
            patient.Allergies = allergies;
            patient.EmergencyContactName = request.EmergencyContactName?.Trim();
            patient.EmergencyContactPhone = request.EmergencyContactPhone?.Trim();

            try
            {
                db.SaveChanges();
                return Results.Ok(PatientResponse.From(patient));
            }
            catch (DbUpdateException)
            {
                return Results.Conflict("A patient with the same National ID already exists.");
            }
        });

        // Disable a patient
        app.MapPatch("/patients/{id}/disable", (AppDbContext db, int id) =>
        {
            var patient = db.Patients.FirstOrDefault(p => p.Id == id);

            if (patient == null)
                return Results.NotFound();

            patient.IsActive = false;
            db.SaveChanges();

            return Results.Ok(PatientResponse.From(patient));
        });

        // Enable a patient
        app.MapPatch("/patients/{id}/enable", (AppDbContext db, int id) =>
        {
            var patient = db.Patients.FirstOrDefault(p => p.Id == id);

            if (patient == null)
                return Results.NotFound();

            patient.IsActive = true;
            db.SaveChanges();

            return Results.Ok(PatientResponse.From(patient));
        });

        // Delete a patient (disabled until roles exist)
        // app.MapDelete("/patients/{id}", (AppDbContext db, int id) =>
        // {
        //     var patient = db.Patients.FirstOrDefault(p => p.Id == id);

        //     if (patient == null)
        //         return Results.NotFound();

        //     db.Patients.Remove(patient);
        //     db.SaveChanges();

        //     return Results.NoContent();
        // });
    }
}
