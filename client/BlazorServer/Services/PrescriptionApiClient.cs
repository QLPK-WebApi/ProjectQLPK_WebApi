using System.Net.Http.Headers;
using BlazorServer.Auth;
using BlazorServer.Models;

namespace BlazorServer.Services;


public class PrescriptionApiClient
{
    private readonly HttpClient _http;
    private readonly TokenProvider _tokenProvider;

    public PrescriptionApiClient(HttpClient http, TokenProvider tokenProvider)
    {
        _http = http;
        _tokenProvider = tokenProvider;
    }


    public void AttachAuthHeader()
    {
        _http.DefaultRequestHeaders.Authorization = string.IsNullOrEmpty(_tokenProvider.Token)
            ? null
            : new AuthenticationHeaderValue("Bearer", _tokenProvider.Token);
    }


    public async Task<PrescriptionModel> CreateAsync(CreatePrescriptionModel model, CancellationToken ct = default)
    {
        AttachAuthHeader();

        var res = await _http.PostAsJsonAsync("api/prescriptions", model, ct);

        if(!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));

        var created = await res.Content.ReadFromJsonAsync<ApiResponse<PrescriptionModel>>(cancellationToken: ct);

        return created.Data!;
    }

    
    public async Task<PrescriptionModel> GetById(int id, CancellationToken ct = default)
    {
        AttachAuthHeader();

        
        var res = await _http.GetAsync($"api/prescriptions/{id}", ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));

        var result = await res.Content.ReadFromJsonAsync<ApiResponse<PrescriptionModel>>(cancellationToken: ct);

        return result.Data;
    }

    public async Task<List<PrescriptionModel>> GetAsync(CancellationToken ct = default)
    {
        AttachAuthHeader();


        var res = await _http.GetAsync("api/prescriptions", ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));

        var result = await res.Content.ReadFromJsonAsync<ApiResponse<List<PrescriptionModel>>>(cancellationToken: ct);

        return result.Data;

    }


    public async Task Delete(int id, CancellationToken ct = default)
    {
        AttachAuthHeader();
        var res = await _http.DeleteAsync($"api/prescriptions/{id}", ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));
    }

    public async Task SaveAsync(SavePrescriptionModel model, CancellationToken ct = default)
    {
        var request = await _http.PostAsJsonAsync("api/prescriptions", model, ct);
        
        if(!request.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(request, ct));
        
    }
}