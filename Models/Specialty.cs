namespace HospitalManager.Models;

public class Specialty
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public List<Doctor> Doctors { get; set; } = [];
}
