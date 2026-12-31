using System.ComponentModel.DataAnnotations;

namespace HospitalManager.Dtos;

public record class SpecialtyRequest([Required, StringLength(100, MinimumLength = 3)] string Name);
