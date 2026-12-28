using HospitalManager.Data;
using HospitalManager.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace HospitalManager.Endpoints;

public static class SpecialtyEndpoint
{
    public static void MapSpecialtyEndpoints(this WebApplication app)
    {
        // List all specialties
        app.MapGet("/specialties", (AppDbContext db) =>
        {
            return db.Specialties.ToList();
        });

        // Get specialty by id
        app.MapGet("/specialties/{id}", (AppDbContext db, int id) =>
        {
            var specialty = db.Specialties.FirstOrDefault(s => s.Id == id);

            if (specialty == null)
                return Results.NotFound();

            return Results.Ok(specialty);
        });

        // Create new specialty
        app.MapPost("/specialties", (AppDbContext db, Specialty newSpecialty) =>
        {
            if (string.IsNullOrWhiteSpace(newSpecialty.Name))
                return Results.BadRequest("Field 'name' cannot be empty.");

            newSpecialty.Name = newSpecialty.Name.Trim();

            if (db.Specialties.Any(s => s.Name == newSpecialty.Name))
                return Results.Conflict("This specialty already exists.");

            newSpecialty.Id = 0;

            db.Specialties.Add(newSpecialty);
            try
            {
                db.SaveChanges();
                return Results.Created($"/specialties/{newSpecialty.Id}", newSpecialty);
            }
            catch (DbUpdateException)
            {
                return Results.Conflict("This specialty already exists.");
            }
        });

        // Update a specialty by id
        app.MapPut("/specialties/{id}", (AppDbContext db, int id, Specialty updatedSpecialty) =>
        {
            var specialty = db.Specialties.FirstOrDefault(s => s.Id == id);

            if (specialty == null)
                return Results.NotFound();

            if (string.IsNullOrWhiteSpace(updatedSpecialty.Name))
                return Results.BadRequest("Field 'name' cannot be empty.");

            specialty.Name = updatedSpecialty.Name.Trim();

            try
            {
                db.SaveChanges();
                return Results.Ok(specialty);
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

            db.Specialties.Remove(specialty);
            db.SaveChanges();

            return Results.NoContent();
        });
    }
}
