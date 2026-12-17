using System.Net.Http.Headers;
using BlazorServer.Auth;
using BlazorServer.Models;

namespace BlazorServer.Services;

public class DoctorApiClient
{
    private readonly HttpClient _http;
    private readonly TokenProvider _tokenProvider;

    public DoctorApiClient(HttpClient http, TokenProvider tokenProvider)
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

    public async Task<List<DoctorModel>> GetDoctorAsync(CancellationToken ct = default)
    {
        AttachAuthHeader();

        var res = await _http.GetAsync("api/doctors", ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));

        var result = await res.Content.ReadFromJsonAsync<ApiResponse<List<DoctorModel>>>(cancellationToken: ct);

        return result?.Data ?? new List<DoctorModel>();
    }

    public async Task<DoctorModel> CreateAsync(CreateDoctorModel model, CancellationToken ct = default)
    {
        AttachAuthHeader();

        var res = await _http.PostAsJsonAsync("api/doctors", model, ct);
        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));

        var result = await res.Content.ReadFromJsonAsync<ApiResponse<DoctorModel>>(cancellationToken: ct);

        return result!.Data!;
    }


    public async Task<List<DoctorModel>> GetDoctorBySpecialtyAsync(int SpecialtyId, CancellationToken ct = default)
    {
        var res = await _http.GetAsync($"api/doctors/by-specialty/{SpecialtyId}", ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));

        var result = await res.Content.ReadFromJsonAsync<ApiResponse<List<DoctorModel>>>(cancellationToken: ct);

        return result?.Data ?? throw new ApiException ("Không tìm thấy bác sĩ nào có chuyên khoa vừa chọn.");
    }
}