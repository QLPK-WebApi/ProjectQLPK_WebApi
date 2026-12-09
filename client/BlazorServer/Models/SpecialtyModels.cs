namespace BlazorServer.Models;

public class SpecialtyModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
};

public class CreateSpecialtyModel
{
    public string Code {get;set;} = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive {get;set;} = true;
}

