using Microsoft.EntityFrameworkCore;

namespace HospitalManager.Models;

[Index(nameof(LicenseNumber), IsUnique = true)]
[Index(nameof(NationalId), IsUnique = true)]
public class Doctor : Person
{
    public required string LicenseNumber { get; set; }
    public List<Specialty> Specialties { get; set; } = [];
}
