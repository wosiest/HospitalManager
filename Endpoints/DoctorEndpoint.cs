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
        app.MapGet("/doctors", (AppDbContext db) =>
        {
            return db.Doctors.Include(d => d.Specialties).ToList().Select(DoctorResponse.From);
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
            if (
                string.IsNullOrWhiteSpace(request.FirstName)
                || string.IsNullOrWhiteSpace(request.LastName)
                || string.IsNullOrWhiteSpace(request.LicenseNumber)
            )
                return Results.BadRequest("One or more required fields are empty.");

            var specialties = db
                .Specialties.Where(s => request.SpecialtyIds.Contains(s.Id))
                .ToList();

            var doctor = new Doctor
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                NationalId = request.NationalId,
                BirthDate = request.BirthDate,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                City = request.City,
                LicenseNumber = request.LicenseNumber,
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

        //TODO: Put & Delete
        
    }
}
