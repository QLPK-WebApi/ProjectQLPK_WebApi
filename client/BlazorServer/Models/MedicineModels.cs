namespace BlazorServer.Models;

public class MedicineModel
{
    public int Id {get;set;}
    public string Code {get;set;} = "";
    public string Name {get;set;} = "";
    
    public string Unit {get;set;} = "";
    public int Stock {get;set;} 
    public bool IsActive {get;set;} = true;
}