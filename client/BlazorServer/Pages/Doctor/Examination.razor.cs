using BlazorServer.Models;
using BlazorServer.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorServer.Pages.Doctor;

public partial class Examination
{
    [Inject] PatientApiClient PatientApi {get;set;} = default!;
    [Inject] MedicalRecordApiClient MedicalRecordApi {get;set;} = default!;

    [Parameter]
    public int PatientId {get;set;}


    private PatientModel? SelectedPatient;

    private List<MedicalRecordModel> MedicalRecords = new();

    private string Reason = "";
    private string Symptoms = "";
    private string Diagnosis = "";
    private string Conclusion = "";

    private string Message = "";
    private bool _loading;
    private string? _error;
    private bool _saving;
    protected override Task OnInitializedAsync()
            => LoadAsync(PatientId);


    private async Task LoadAsync(int id)
    {
        try
        {
            _loading = true;
            _error = null;

            SelectedPatient = await PatientApi.GetByIdAsync(id);


            MedicalRecords = await MedicalRecordApi.GetByPatientIdAsync(SelectedPatient.Id);

        }
        catch (ApiException ex) { _error = ex.Message; }

        catch(Exception ex) { _error = "Lỗi hệ thống:" + ex.Message; }

        finally { _loading = false; }


    }


    // Tính tuổi
    private int GetAge(DateTime dateOfBirth)
    {
        var today = DateTime.Today;

        int age = today.Year - dateOfBirth.Year;

        if (dateOfBirth.Date > today.AddYears(-age))
            age--;

        return age;
    }

    private async Task SaveExamination()
    {
        // TODO: Lưu bệnh án
        if (string.IsNullOrWhiteSpace(Reason))
        {
            Message = "Vui lòng nhập lý do khám!";
            return;
        }

        if (string.IsNullOrWhiteSpace(Diagnosis))
        {
            Message = "Vui lòng nhập chuẩn đoán!";
            return;
        }

        try
        {
            _saving = true;
            Message = "";
            _error = null;

            var request = new CreateMedicalRecordModel
            {
                PatientId = SelectedPatient!.Id,
                Reason = Reason,
                Symptoms = Symptoms,
                Diagnosis = Diagnosis,
                Conclusion = Conclusion
            };

            //  Gọi Api lưu bệnh án 
            await MedicalRecordApi.CreateAsync(request);

            // Tải lại lịch sử khám 
            MedicalRecords = await MedicalRecordApi.GetByPatientIdAsync(SelectedPatient.Id);

            Message = "Lưu bệnh án thành công!";


            //Xóa nội dung đã nhập
            Reason = "";
            Symptoms = "";
            Diagnosis = "";
            Conclusion = "";
        }
        catch (ApiException ex) { _error = ex.Message; }

        finally { _saving = false; }


    }
}