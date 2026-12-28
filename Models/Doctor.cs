
namespace HospitalManager.Models;

public class Doctor : Person
{
    public required string LicenseNumber { get; set; }
    public List<Specialty> Specialties { get; set; } = [];
    
}
