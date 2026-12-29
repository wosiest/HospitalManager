using HospitalManager.Data;
using HospitalManager.Dtos;
using HospitalManager.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManager.Endpoints;

public static class SpecialtyEndpoint
{
    public static void MapSpecialtyEndpoints(this WebApplication app)
    {
        // List all specialties
        app.MapGet("/specialties", (AppDbContext db) =>
        {
            return db.Specialties.OrderBy(s => s.Name).ToList().Select(SpecialtyResponse.From);
        });

        // Get specialty by id
        app.MapGet("/specialties/{id}", (AppDbContext db, int id) =>
        {
            var specialty = db.Specialties.FirstOrDefault(s => s.Id == id);

            if (specialty == null)
                return Results.NotFound();

            return Results.Ok(SpecialtyResponse.From(specialty));
        });

        // Create new specialty
        app.MapPost("/specialties", (AppDbContext db, SpecialtyRequest request) =>
        {
            var specialty = new Specialty { Name = request.Name.Trim() };

            if (db.Specialties.Any(s => s.Name == specialty.Name))
                return Results.Conflict("This specialty already exists.");

            db.Specialties.Add(specialty);

            try
            {
                db.SaveChanges();
                return Results.Created(
                    $"/specialties/{specialty.Id}",
                    SpecialtyResponse.From(specialty)
                );
            }
            catch (DbUpdateException)
            {
                return Results.Conflict("This specialty already exists.");
            }
        });

        // Update a specialty by id
        app.MapPut("/specialties/{id}", (AppDbContext db, int id, SpecialtyRequest request) =>
        {
            var specialty = db.Specialties.FirstOrDefault(s => s.Id == id);

            if (specialty == null)
                return Results.NotFound();

            specialty.Name = request.Name.Trim();

            try
            {
                db.SaveChanges();
                return Results.Ok(SpecialtyResponse.From(specialty));
            }
            catch (DbUpdateException)
            {
                return Results.Conflict("This specialty already exists.");
            }
        });

        // Delete a specialty by id
        app.MapDelete("/specialties/{id}", (AppDbContext db, int id) =>
        {
            var specialty = db.Specialties.FirstOrDefault(s => s.Id == id);

            if (specialty == null)
                return Results.NotFound();

            if (db.Doctors.Any(d => d.Specialties.Any(s => s.Id == id)))
                return Results.Conflict("This specialty is assigned to one or more doctors.");

            db.Specialties.Remove(specialty);
            db.SaveChanges();

            return Results.NoContent();
        });
    }
}
