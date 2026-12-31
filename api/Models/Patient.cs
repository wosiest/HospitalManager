using Microsoft.EntityFrameworkCore;

namespace HospitalManager.Models;

[Index(nameof(NationalId), IsUnique = true)]
public class Patient : Person
{
    public string? BloodType { get; set; }
    public AllergyStatus AllergyStatus { get; set; }
    public List<string> Allergies { get; set; } = [];
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }
}
