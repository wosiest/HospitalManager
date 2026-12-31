using HospitalManager.Models;

namespace HospitalManager.Dtos;

public record class PatientResponse(
    int Id,
    string FirstName,
    string LastName,
    string NationalId,
    DateOnly BirthDate,
    string? Email,
    string? PhoneNumber,
    string? City,
    string? BloodType,
    string? EmergencyContactName,
    string? EmergencyContactPhone,
    DateTime RegistrationDate,
    AllergyStatus AllergyStatus,
    List<string> Allergies,
    bool IsActive
)
{
    public static PatientResponse From(Patient p) =>
        new(
            p.Id,
            p.FirstName,
            p.LastName,
            p.NationalId,
            p.BirthDate,
            p.Email,
            p.PhoneNumber,
            p.City,
            p.BloodType,
            p.EmergencyContactName,
            p.EmergencyContactPhone,
            p.RegistrationDate,
            p.AllergyStatus,
            p.Allergies,
            p.IsActive
        );
}
