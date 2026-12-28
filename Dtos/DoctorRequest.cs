namespace HospitalManager.Dtos;

public record class DoctorRequest(
    string FirstName,
    string LastName,
    string NationalId,
    DateOnly BirthDate,
    string? Email,
    string? PhoneNumber,
    string? City,
    string LicenseNumber,
    List<int> SpecialtyIds
);
