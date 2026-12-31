using Microsoft.EntityFrameworkCore;

namespace HospitalManager.Models;

[Index(nameof(Name), IsUnique = true)]
public class Specialty
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public List<Doctor> Doctors { get; set; } = [];
}
