using BlazorServer.Models;
using BlazorServer.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;
using MudBlazor.Services;

namespace BlazorServer.Pages.Admin;


public partial class Catalog
{
    [Inject] private SpecialtyApiClient SpecialtyApi {get;set;} = default!;
    [Inject] private DoctorApiClient DoctorApi {get;set;} = default!;
    [Inject] private ServiceApiClient ServiceApi { get; set; } = default!;
    [Inject] private MedicineApiClient MedicineApi { get; set; } = default!;


    private List<DoctorModel> _doctors = new();
    private List<ServiceModel> _services = new();
    private List<MedicineModel> _medicines = new();
    private List<SpecialtyModel> _specialties = new();


    private string? _error;
    private bool _loading;
    private bool _saving;
    private bool _showDialog;

    private CatalogType _selectedCatalogType;

    private int ActiveTabIndex { get; set; } = 0;
    
    private void OpenCreate()
    {
        if(_selectedCatalogType == CatalogType.Doctor)
            return;

        _selectedCatalogType = ActiveTabIndex switch
        {
            0 => CatalogType.Specialty,
            2 => CatalogType.Service,
            3 => CatalogType.Medicine,
            _ => CatalogType.Doctor
            
        };

        _showDialog = true;
    }
    private void OnCreated()
    {
        _showDialog = false;
    }
    protected override async Task OnInitializedAsync()
    {
        _loading = true;
        _error = null;
        try
        {
            await LoadSpecialties();
            await LoadDoctors();
            await LoadServices();
            await LoadMedicines();
        }
        finally {_loading = false;}
        
    }

    private async Task LoadSpecialties()
    {

        try
        {
            _specialties = await SpecialtyApi.GetSpecialtyAsync();
        }
        catch (ApiException ex) {_error = ex.Message;}

        catch {_error = "Không kết nối được tới API.";}

    }

    private async Task LoadDoctors()
    {

        try
        {
            _doctors = await DoctorApi.GetDoctorAsync();
        }
        catch (ApiException ex) { _error = ex.Message; }

        catch { _error = "Không kết nối được tới API."; }

        
    }

    private async Task LoadServices()
    {

        try
        {
            _services = await ServiceApi.GetServiceAsync();
        }
        catch (ApiException ex) { _error = ex.Message; }

        catch { _error = "Không kết nối được tới API."; }

        
    }

    private async Task LoadMedicines()
    {

        try
        {
            _medicines = await MedicineApi.GetMedicineAsync();
        }
        catch (ApiException ex) { _error = ex.Message; }

        catch { _error = "Không kết nối được tới API."; }

        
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
    


    private string _keyword = string.Empty;

    private SpecialtyModel? _selectedSpecialty;
    private DoctorModel? _selectedDoctor;
    private ServiceModel? _selectedService;
    private MedicineModel? _selectedMedicine;

    private void OnSearchKey(KeyboardEventArgs e)
    {
        if (e.Key == "Enter")
            SearchAsync();
    }

    private void SearchAsync()
    {

        if (string.IsNullOrWhiteSpace(_keyword))
            return;

        string keyword = _keyword.Trim();

        switch (ActiveTabIndex)
        {
            case 0:
                _selectedSpecialty = _specialties.FirstOrDefault(s => s.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase));
                break;

            case 1:
                _selectedDoctor = _doctors.FirstOrDefault(d => d.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase));
                break;

            case 2:
                _selectedService = _services.FirstOrDefault(sv => sv.ServiceName.Contains(keyword, StringComparison.OrdinalIgnoreCase) || sv.ServiceCode.Contains(keyword, StringComparison.OrdinalIgnoreCase));
                break;

            case 3:
                _selectedMedicine = _medicines.FirstOrDefault(m => m.MedicineName .Contains(keyword, StringComparison.OrdinalIgnoreCase) || m.MedicineCode.Contains(keyword, StringComparison.OrdinalIgnoreCase));
                break;
        }
        
        StateHasChanged();
    }

    private void SelectSpecialty (SpecialtyModel specialty)
        => _selectedSpecialty = specialty;
    
    private void SelectDoctor (DoctorModel doctor)
        => _selectedDoctor = doctor;

    private void SelectService (ServiceModel service)
        => _selectedService = service;
    
    private void SelectMedicine (MedicineModel medicine)
        => _selectedMedicine = medicine;

    


}


