using System.ComponentModel.DataAnnotations;

namespace HospitalManager.Dtos;

public record class DoctorRequest(
    [Required] string FirstName,
    [Required] string LastName,
    [Required] string NationalId,
    [Required] DateOnly? BirthDate,
    [EmailAddress] string? Email,
    string? PhoneNumber,
    string? City,
    [Required] string LicenseNumber,
    [Required] List<int> SpecialtyIds
);
