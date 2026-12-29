using HospitalManager.Data;
using HospitalManager.Dtos;
using HospitalManager.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManager.Endpoints;

public static class DoctorEndpoint
{
    public static void MapDoctorEndpoints(this WebApplication app)
    {
        // List all doctors
        app.MapGet("/doctors", (AppDbContext db, int? specialtyId, bool includeInactive = false) =>
        {
            return db
                .Doctors.Include(d => d.Specialties)
                .Where(d => includeInactive || d.IsActive)
                .Where(d => specialtyId == null || d.Specialties.Any(s => s.Id == specialtyId))
                .OrderBy(d => d.LastName)
                .ThenBy(d => d.FirstName)
                .ToList()
                .Select(DoctorResponse.From);
        });

        // Get doctor by id
        app.MapGet("/doctors/{id}", (AppDbContext db, int id) =>
        {
            var doctor = db.Doctors.Include(d => d.Specialties).FirstOrDefault(d => d.Id == id);

            if (doctor == null)
                return Results.NotFound();

            return Results.Ok(DoctorResponse.From(doctor));
        });

        // Create new doctor
        app.MapPost("/doctors", (AppDbContext db, DoctorRequest request) =>
        {
            var specialties = db
                .Specialties.Where(s => request.SpecialtyIds.Contains(s.Id))
                .ToList();

            if (specialties.Count != request.SpecialtyIds.Distinct().Count())
                return Results.BadRequest("One or more specialties do not exist.");

            var doctor = new Doctor
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                NationalId = request.NationalId.Trim(),
                BirthDate = request.BirthDate!.Value,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                City = request.City,
                LicenseNumber = request.LicenseNumber.Trim(),
                RegistrationDate = DateTime.Now,
                Specialties = specialties,
            };

            db.Doctors.Add(doctor);

            try
            {
                db.SaveChanges();
                return Results.Created($"/doctors/{doctor.Id}", DoctorResponse.From(doctor));
            }
            catch (DbUpdateException)
            {
                return Results.Conflict(
                    "A doctor with this License Number or National ID already exists."
                );
            }
        });

        //Update an existing doctor
        app.MapPut("/doctors/{id}", (AppDbContext db, DoctorRequest request, int id) =>
        {
            var doctor = db.Doctors.Include(d => d.Specialties).FirstOrDefault(d => d.Id == id);

            if (doctor == null)
                return Results.NotFound();

            var specialties = db
                .Specialties.Where(s => request.SpecialtyIds.Contains(s.Id))
                .ToList();

            if (specialties.Count != request.SpecialtyIds.Distinct().Count())
                return Results.BadRequest("One or more specialties do not exist.");

            doctor.FirstName = request.FirstName.Trim();
            doctor.LastName = request.LastName.Trim();
            doctor.NationalId = request.NationalId.Trim();
            doctor.BirthDate = request.BirthDate!.Value;
            doctor.Email = request.Email;
            doctor.PhoneNumber = request.PhoneNumber;
            doctor.City = request.City;
            doctor.LicenseNumber = request.LicenseNumber.Trim();
            doctor.Specialties = specialties;

            try
            {
                db.SaveChanges();
                return Results.Ok(DoctorResponse.From(doctor));
            }
            catch (DbUpdateException)
            {
                return Results.Conflict(
                    "A doctor with this License Number or National ID already exists."
                );
            }
        });

        // Disable a doctor
        app.MapPatch("/doctors/{id}/disable", (AppDbContext db, int id) =>
        {
            var doctor = db.Doctors.Include(d => d.Specialties).FirstOrDefault(d => d.Id == id);

            if (doctor == null)
                return Results.NotFound();

            doctor.IsActive = false;
            db.SaveChanges();

            return Results.Ok(DoctorResponse.From(doctor));
        });

        // Enable a doctor
        app.MapPatch("/doctors/{id}/enable", (AppDbContext db, int id) =>
        {
            var doctor = db.Doctors.Include(d => d.Specialties).FirstOrDefault(d => d.Id == id);

            if (doctor == null)
                return Results.NotFound();

            doctor.IsActive = true;
            db.SaveChanges();

            return Results.Ok(DoctorResponse.From(doctor));
        });

        // Delete a doctor
        // app.MapDelete("/doctors/{id}", (AppDbContext db, int id) =>
        // {
        //     var doctor = db.Doctors.FirstOrDefault(d => d.Id == id);

        //     if (doctor == null)
        //         return Results.NotFound();

        //     db.Doctors.Remove(doctor);
        //     db.SaveChanges();

        //     return Results.NoContent();
        // });
    }
}
