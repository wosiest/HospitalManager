using HospitalManager.Models;

namespace HospitalManager.Dtos;

public record DoctorResponse(
    int Id,
    string FirstName,
    string LastName,
    string NationalId,
    DateOnly BirthDate,
    string? Email,
    string? PhoneNumber,
    string? City,
    string LicenseNumber,
    DateTime RegistrationDate,
    bool IsActive,
    List<SpecialtyResponse> Specialties
)
{
    public static DoctorResponse From(Doctor d) =>
        new(
            d.Id,
            d.FirstName,
            d.LastName,
            d.NationalId,
            d.BirthDate,
            d.Email,
            d.PhoneNumber,
            d.City,
            d.LicenseNumber,
            d.RegistrationDate,
            d.IsActive,
            [.. d.Specialties.Select(SpecialtyResponse.From)]
        );
}
