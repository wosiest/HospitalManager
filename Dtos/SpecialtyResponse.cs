using HospitalManager.Models;

namespace HospitalManager.Dtos;

public record SpecialtyResponse(int Id, string Name)
{
    public static SpecialtyResponse From(Specialty s) => new(s.Id, s.Name);
}
