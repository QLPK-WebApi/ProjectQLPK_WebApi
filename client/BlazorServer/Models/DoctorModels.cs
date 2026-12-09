
using System.Text.Json.Serialization;

namespace BlazorServer.Models;

public class DoctorModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";


    [JsonPropertyName("specialties")]
    public List<string> SpecialtyNames { get; set; } = new();
}

public class CreateDoctorModel
{
    public string FullName { get; set; } = "";
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public List<string> Specialties { get; set; } = new();
}