using System.Net.Http.Headers;
using BlazorServer.Auth;
using BlazorServer.Models;

namespace BlazorServer.Services;


public class PatientApiClient
{
    private readonly HttpClient _http;
    private readonly TokenProvider _tokenProvider;

    public PatientApiClient(HttpClient http, TokenProvider tokenProvider)
    {
        _http = http;
        _tokenProvider = tokenProvider;
    }


    private void AttachAuthHeader()
    {
        _http.DefaultRequestHeaders.Authorization = string.IsNullOrWhiteSpace(_tokenProvider.Token)
            ? null
            : new AuthenticationHeaderValue("Bearer", _tokenProvider.Token);
    }

    public async Task<PatientModel> GetByIdAsync(int patientId, CancellationToken ct = default)
    {
        AttachAuthHeader();

        var result = await _http.GetAsync($"api/patients/{patientId}", ct);

        if (!result.IsSuccessStatusCode)
        {
            throw new ApiException(await AuthApiClient.ReadMessageAsync(result, ct));
        }

        var res = await result.Content.ReadFromJsonAsync<ApiResponse<PatientModel>>(cancellationToken: ct);
        return res?.Data ?? new PatientModel();
    }


    // cảnh báo dị ứng thuốc
    public async Task<List<PatientAllergiesModel>> GetAllergiesAsync(int patientId, CancellationToken ct = default)
    {
        var res = await _http.GetAsync($"api/patients/{patientId}/allergies", ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));

        var result = await res.Content.ReadFromJsonAsync<ApiResponse<List<PatientAllergiesModel>>>(cancellationToken: ct);

        return result?.Data ?? new List<PatientAllergiesModel>();
    }


    public async Task<PatientProfileModel> GetProfileAsync( CancellationToken ct = default)
    {
        AttachAuthHeader();


        var res = await _http.GetAsync($"api/patients/profile", ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));

        var result = await res.Content.ReadFromJsonAsync<ApiResponse<PatientProfileModel>>(cancellationToken: ct);

        return result?.Data ?? new PatientProfileModel();
    }


    

    public async Task UpdateProfileAsync(UpdatePatientProfileModel model, CancellationToken ct = default)
    {
        var res = await _http.PutAsJsonAsync($"api/patients", model, ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));
    }


    
}