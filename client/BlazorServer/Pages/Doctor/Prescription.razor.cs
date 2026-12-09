using BlazorServer.Models;
using BlazorServer.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.JSInterop;

namespace BlazorServer.Pages.Doctor;

public partial class Prescription
{
    [Inject] IJSRuntime JS {get;set;} = default!;
    [Inject] private MedicineApiClient medicineApi {get;set;} = default!;

    [Inject] private PrescriptionApiClient prescriptionApi {get;set; }= default!;

    [Inject] private PatientApiClient patientApi {get;set;} = default!;

    [Parameter]
    public int MedicalRecordId {get;set;}

    private PatientModel SelectedPatient {get;set;}= new();
    private MedicineModel? SelectedMedicine {get;set;}    

    private SavePrescriptionModel Prescriptions {get;set;} = new();
    private string SearchMedicine = string.Empty;
    private string DoctorNote = string.Empty;
    private string Message = "";
    private bool _loading;
    private bool _saving;
    private string? _error;


    protected override async Task OnInitializedAsync()
    {
        // Khởi tạo dữ liệu màn hình
        Prescriptions.MedicalRecordId = MedicalRecordId;

        await LoadAsync(0);
    }


    private async  Task LoadAsync(int id)
    {
        try
        {
            _loading = true;
            _error = null;

            SelectedPatient = await patientApi.GetByIdAsync(id);

            await LoadWarningAsync();

        }
        catch (ApiException ex) {_error = ex.Message;}

        catch {_error = "Không kết nối được API.";}
        finally {_loading = false;}
    }


    private async Task<IEnumerable<MedicineModel>> SearchMedicines(string medicineName, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(medicineName))
            return new List<MedicineModel>();

        return await medicineApi.SearchMedicinesAsync(medicineName, ct);
    }



    private void AddMedicine()
    {
        if (SelectedMedicine == null)
            return;

        bool exists = Prescriptions.Medicines.Any(
            m => m.MedicineId == SelectedMedicine.Id
        );

        if (exists)
            return;
        
        Prescriptions.Medicines.Add(new PrescriptionDetailModel
        {
            MedicineId = SelectedMedicine.Id,
            MedicineName = SelectedMedicine.MedicineName,
            Dosage = "",
            Quantity = 1,
            Instruction = ""
        });

        SelectedMedicine = null;
    }

    private void RemoveMedicine(PrescriptionDetailModel medicine)
    {
        Prescriptions.Medicines.Remove(medicine);
    }


    private bool ValidateMedicines()
    {
        if (Prescriptions.Medicines.Count == 0)
        {
            Message = "Vui lòng thêm ít nhất một loại thuốc!";
            return false;
        }
        foreach (var item in Prescriptions.Medicines)
        {
            if (item.Quantity <= 0)
            {
                Message = $"Số lượng {item.MedicineName} không hợp lệ!";
                return false;
            }

            if (string.IsNullOrWhiteSpace(item.Dosage))
            {
                Message = $"Vui lòng nhập liều dùng của {item.MedicineName}!";
                return false;
            }
        }

        return true;
    }



    // Xử lý cảnh báo :
    [Parameter]
    public int PatientId {get;set;}
    
    private List<PatientAllergiesModel> Allergies = new();
    private List<LowStockMedicineModel> LowStockMedicines = new();   

    private async Task LoadAllergiesAsync()
    {
        Allergies = await patientApi.GetAllergiesAsync(PatientId);
    }

    private async Task LoadLowStockAsync()
    {
        LowStockMedicines = await medicineApi.GetLowStockAsync();
    }

    private async Task LoadWarningAsync()
    {
        try
        {
            _loading = true;
            _error = null;

            var allergy = patientApi.GetAllergiesAsync(PatientId);
            
            var stock = medicineApi.GetLowStockAsync();

            await Task.WhenAll(allergy, stock);

            Allergies = await allergy;
            LowStockMedicines = await stock;
        }
        catch (ApiException ex) {_error = ex.Message;}
        
        finally{_loading = false;}


    }





    private async Task SaveAndPrint()
    {
        // Lưu đơn và in đơn
        if (!ValidateMedicines())
            return;

        try
        {
            _saving = true;
            _error = null;
            
            await prescriptionApi.SaveAsync(Prescriptions);

            Message = "Lưu đơn thuốc thành công";

            await PrintPrescription();
        }
        catch (ApiException ex) {_error = ex.Message;}
        catch {_error = "Không lưu được kết quả.";}
        
        finally{_saving = false;}
    }

    private async Task PrintPrescription()
    {
        await JS.InvokeVoidAsync("window.print");
    }
}