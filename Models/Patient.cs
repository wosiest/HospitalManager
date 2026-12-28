namespace HospitalManager.Models;

public class Patient : Person
{
    public string? BloodType { get; set; }
    public AllergyStatus AllergyStatus { get; set; }
    public string? Allergies { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }
}
