using System.ComponentModel;

namespace BlazorServer.Models;

public class CatalogModel
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    // public string? Phone { get; set; }
    // public string? Email { get; set; }
    // public List<string> SpecialtyNames { get; set; }  = new();

    public string Unit {get;set;} = string.Empty;
    public decimal Price { get; set; }
    public int Quantity {get;set;}
    public int Stock {get;set;}
}

public enum CatalogType
{
    Specialty,
    Doctor,
    Service,
    Medicine

}