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
        return res?.Data!;
    }
}