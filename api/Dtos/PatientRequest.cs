using System.ComponentModel.DataAnnotations;
using HospitalManager.Models;

namespace HospitalManager.Dtos;

public record class PatientRequest(
    [Required] string FirstName,
    [Required] string LastName,
    [Required] string NationalId,
    [Required] DateOnly? BirthDate,
    [EmailAddress] string? Email,
    string? PhoneNumber,
    string? City,
    string? BloodType,
    string? EmergencyContactName,
    string? EmergencyContactPhone,
    [Required] AllergyStatus? AllergyStatus,
    List<string>? Allergies
);
