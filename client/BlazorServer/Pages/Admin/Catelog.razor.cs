using BlazorServer.Models;

namespace BlazorServer.Pages.Admin;


public partial class Catalog
{
    private int ActiveTabIndex { get; set; } = 0;

    private List<DoctorModel> _doctors = new();
    private List<ServiceModel> _services = new();
    private List<MedicineModel> _medicines = new();
    private List<SpecialtyModel> _specialties = new();
    private void AddNew()
    {

        switch (ActiveTabIndex)
        {
            case 0:
                break;

            case 1:
                break;

            case 2:
                break;

            case 3:
                break;
        }
    }

    private string GetListTitle() => ActiveTabIndex switch
    {
        0 => "Danh sách chuyên khoa",
        1 => "Danh sách bác sĩ",
        2 => "Danh sách dịch vụ",
        3 => "Danh sách thuốc",
        _ => "Danh sách",
    };


    private string GetFormTitle() => ActiveTabIndex switch
    {
        0 => "Thông tin chuyên khoa",
        1 => "Thông tin bác sĩ",
        2 => "Thông tin dịch vụ",
        3 => "Thông tin thuốc",
        _ => "Thông tin danh mục"

    };
    private void CancelForm()
    {
    }

    private void SaveForm()
    {
        switch (ActiveTabIndex)
        {
            case 0:
                break;

            case 1:
                break;

            case 2:
                break;

            case 3:
                break;
        }
    }
}


/*
    private List<SpecialtyModel> _specialties = new()
    {
        new()
        {
            Code = "Khoa Nội",
            Name = "Nội tổng quát",
            Description = "Khám và điều trị nội khoa"
        },

        new()
        {
            Code = "Khoa Nhi",
            Name = "Nhi khoa",
            Description = "Khám cho trẻ em dưới 15 tuổi"
        },

        new()
        {
            Code = "Khoa RHM",
            Name = "Răng hàm mặt",
            Description = "Nha khoa tổng quát"
        },

        new()
        {
            Code = "Khoa TMH",
            Name = "Tai mũi họng",
            Description = "Khám và điều trị Tai mũi họng"
        }
    }; 

*/