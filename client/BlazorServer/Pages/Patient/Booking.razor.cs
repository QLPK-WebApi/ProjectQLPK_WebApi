using BlazorServer.Models;
using BlazorServer.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BlazorServer.Pages.Patient;


public partial class Booking
{
    [Inject] private SpecialtyApiClient _specialtyApi {get;set;} = default!;
    [Inject] private DoctorApiClient _doctorApi {get;set;} = default!;
    [Inject] private AppointmentApiClient _appointmentApi {get;set;} = default!;

    public string PatientName {get;set;} = string.Empty;

    private int? selectedSpecialty;
    private string? selectedDoctor;
    private DateTime? selectedDate = DateTime.Today;
    private string? selectedTime;


    private List<SpecialtyModel> _specialties = new();
    private List<DoctorModel> _doctors = new();

    // Danh sách khung giờ
    private List<AvailableSlotModel> _slot = new();

    private List<AppointmentModel> _appointments = new();
    

    private bool _loading;
    private string? _error;
    private string? reason;
    private string? notes;


    private bool CanBook =>
        selectedSpecialty.HasValue &&
        !string.IsNullOrEmpty(selectedDoctor)  &&
        selectedDate.HasValue;


    protected override async Task OnInitializedAsync()
    {
        _loading = true;
        _error = null;

        try
        {
            _specialties = await _specialtyApi.GetSpecialtyAsync();
                

            _doctors = await _doctorApi.GetDoctorAsync();
                
        }
        catch (ApiException ex) {_error = ex.Message;}
        catch {_error = "Không kết nối được tới API.";}

        finally {_loading = false;}
    }

    private async Task OnSpecialtyChanged (int? specialtyId)
    {
        Console.WriteLine($@"ID chuyên khoa được chọn: {specialtyId}");
        selectedSpecialty = specialtyId;

        selectedDoctor = null;
        selectedDate = null;
        selectedTime = null;
        _slot.Clear();
        _doctors.Clear();

        if (specialtyId == null)
            return;

        _loading = true;
        _error = null;

        try
        {
            _doctors = await _doctorApi.GetDoctorBySpecialtyAsync(specialtyId.Value);
        }
        catch (ApiException ex) {_error = ex.Message;}
        catch {_error = "Không kết nối được tới API.";}

        finally {_loading = false;}
    }

    private void OnDoctorChanged (string? doctorName)
    {
        selectedDoctor = doctorName;

        selectedDate = null;
        selectedTime = null;
        _slot.Clear();
    }

    private async Task OnDateChanged(DateTime? date)
    {
        selectedDate = date;
        selectedTime = null;

        _slot.Clear();

        if (!string.IsNullOrEmpty(selectedDoctor) || !date.HasValue)
            return;
        
        _loading = true;
        _error = null;

        try
        {
            _slot = await _appointmentApi.GetAvailableSlotsAsync(selectedDoctor ?? string.Empty, date.Value);
        }
        catch (ApiException ex) {_error = ex.Message;}
        catch {_error = "Không tải được khung giờ.";}

        finally {_loading = false;}
    }

    private void SelectTime(string time)
    {
        selectedTime = time;
    }


    // Đặt lịch
    private async Task BookAppointment()
    {
        if (!CanBook)
            return;

        try
        {
            var appointmentTime = DateTime.Parse($"{selectedDate!.Value:yyyy-MM-dd} {selectedTime}");

            var request = new CreateAppointmentModel
            {
                PatientName = PatientName,
                DoctorName = selectedDoctor ?? string.Empty,
                AppointmentTime = appointmentTime,
                Reason = reason,
                Notes = notes
            };

            var respose = await _appointmentApi.CreateAsync(request);

            _appointments = await _appointmentApi.GetAppointmentAsync();

            selectedSpecialty = null;
            selectedDoctor = null;
            selectedDate = DateTime.Today;
            selectedTime = null;

            reason = null;
            notes = null;

            _doctors.Clear();
            _slot.Clear();
        }
        catch (ApiException ex) {_error = ex.Message;}
        catch {_error = "Có lỗi khi đặt lịch. Vui lòng thử lại!";}

        finally {_loading = false;}
    }


    private Color GetColor(AppointmentStatus status)
    {
        return status switch
        {
            AppointmentStatus.Confirmed => Color.Success,
            AppointmentStatus.Waiting => Color.Warning,
            AppointmentStatus.InProgress => Color.Info,
            AppointmentStatus.Completed => Color.Secondary,
            AppointmentStatus.Cancelled => Color.Error,
            _ => Color.Default
        };
    }


    
}