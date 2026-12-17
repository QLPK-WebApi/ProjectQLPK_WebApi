using System.Net.Http.Headers;
using BlazorServer.Auth;
using BlazorServer.Models;

namespace BlazorServer.Services;

public class MedicalRecordApiClient
{
    private readonly HttpClient _http;
    private readonly TokenProvider _tokenProvider;

    public MedicalRecordApiClient(HttpClient http, TokenProvider tokenProvider)
    {
        _http = http;
        _tokenProvider = tokenProvider;
    }

    public void AttachAuthHeader()
    {
        _http.DefaultRequestHeaders.Authorization = string.IsNullOrWhiteSpace(_tokenProvider.Token)
            ? null 
            : new AuthenticationHeaderValue("Bearer", _tokenProvider.Token);
    }

    public async Task<List<MedicalRecordModel>> GetByPatientIdAsync(int patientId, CancellationToken ct = default)
    {
        AttachAuthHeader();

        var request = await _http.GetAsync($"api/patients/medical-records/{patientId}");
        if (!request.IsSuccessStatusCode)
        {
            throw new ApiException(await AuthApiClient.ReadMessageAsync(request, ct));
        }

        var result = await request.Content.ReadFromJsonAsync<ApiResponse<List<MedicalRecordModel>>>(cancellationToken: ct);

        return result?.Data ?? [];
    }

    public async Task<MedicalRecordModel> CreateAsync(CreateMedicalRecordModel model, CancellationToken ct = default)
    {
        AttachAuthHeader();

        var res = await _http.PostAsJsonAsync($"api/patients/medical-records", model, ct);

        if (!res.IsSuccessStatusCode)
        {
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));
        }

        var created = await res.Content.ReadFromJsonAsync<ApiResponse<MedicalRecordModel>>(cancellationToken: ct);

        return created!.Data!;
    }



    // Lấy danh sách lượt khám
    public async Task<List<MedicalVisit>> GetVisitsAsync(CancellationToken ct = default)
    {
        AttachAuthHeader();

        var res = await _http.GetAsync("api/medical-record/visits", ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res,ct));
        
        var result = await res.Content.ReadFromJsonAsync<ApiResponse<List<MedicalVisit>>>(cancellationToken: ct);

        return result?.Data ?? new List<MedicalVisit>();
    }


    // Lấy chi tiết lượt khám
    public async Task<MedicalVisit?> GetVisitDetailAsync(int id, CancellationToken ct = default)
    {
        AttachAuthHeader();

        var res = await _http.GetAsync($"api/medical-record/visits/{id}", ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));
        
        var result = await res.Content.ReadFromJsonAsync<ApiResponse<MedicalVisit>>(cancellationToken: ct);

        return result?.Data;
    }
}