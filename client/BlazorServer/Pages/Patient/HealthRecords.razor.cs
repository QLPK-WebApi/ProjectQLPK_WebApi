using BlazorServer.Models;
using BlazorServer.Services;

namespace BlazorServer.Pages.Patient;


public partial class HealthRecords
{
    private List<MedicalVisit> Visits = new();

    private MedicalVisit? SelectedVisit;
    private bool _loading;
    private string? _error;

    protected override async Task OnInitializedAsync()
    {
        await LoadVisits();
    }

    private async Task LoadVisits()
    {
        _loading = true;
        _error = null;

        try
        {
            Visits = await MedicalRecordApi.GetVisitsAsync();

            if (Visits.Any())
            {
                await SelectVisit(Visits[0].Id);
            }

        }
        catch (ApiException ex) { _error = ex.Message; }
        catch { _error = "Không kết nối được tới API."; }

        finally { _loading = false; }

    }

    private async Task SelectVisit(int id)
    {
        SelectedVisit = await MedicalRecordApi.GetVisitDetailAsync(id);
    }


    private void DowloadRecord()
    {

    }
}