using System.ComponentModel.DataAnnotations;

namespace HospitalManager.Dtos;

public record class SpecialtyRequest([Required] string Name);
