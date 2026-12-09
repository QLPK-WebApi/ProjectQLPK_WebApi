namespace BlazorServer.Models;

public class ServiceModel
{
    public int Id { get; set; }
    public string ServiceCode { get; set; } = "";
    public string ServiceName { get; set; } = "";
    public string? Category { get; set; }
    public decimal Price { get; set; }
    public string Description { get; set; } = "";
    public bool Selected { get; set; }
}

public class CreateServiceModel
{
    public string ServiceCode { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Description { get; set; }
}




public class ServiceOrderModel
{
    public int Id { get; set; }

    public string OrderCode { get; set; } = "";

    public int MedicalRecordId { get; set; }
    public int PatientId { get; set; }
    public string PatientName { get; set; } = "";

    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = "";

    public DateTime OrderDate { get; set; } = DateTime.Now;

    public List<ServiceModel> Services { get; set; } = new();

    public string Status { get; set; } = "Draft";
}

public class CreateServiceOrderModel
{
    public int PatientId {get;set;}

    public List<int> ServiceIds {get;set;} = new();
}





public class TestResultModel
{
    public int Id { get; set; }
    public int ServiceOrderId { get; set; }
    public string Name { get; set; } = "";

    public string Value { get; set; } = "";
    public string Reference { get; set; } = "";

    public bool IsAbnormal { get; set; }
}

public class SaveTestResultModel
{
    public int OrderDetailId {get;set;}

    public List<TestResultModel> Results {get;set;} = new();
}


