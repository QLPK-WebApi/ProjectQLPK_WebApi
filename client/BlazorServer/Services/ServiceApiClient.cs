using System.Net.Http.Headers;
using BlazorServer.Auth;
using BlazorServer.Models;

namespace BlazorServer.Services;

public class ServiceApiClient
{
    private readonly HttpClient _http;
    private readonly TokenProvider _tokenProvider;

    public ServiceApiClient(HttpClient http, TokenProvider tokenProvider)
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

    public async Task<List<ServiceModel>> GetServiceAsync(CancellationToken ct = default)
    {
        AttachAuthHeader();

        var res = await _http.GetAsync("api/services", ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));

        var result = await res.Content.ReadFromJsonAsync<ApiResponse<List<ServiceModel>>>(cancellationToken: ct);

        return result?.Data ?? new List<ServiceModel>();
    }

    public async Task<ServiceModel> GetByIdAsync(int id, CancellationToken ct = default)
    {
        AttachAuthHeader();

        var service = await _http.GetAsync($"api/services/{id}", ct);

        if(!service.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(service, ct));

        var result = await service.Content.ReadFromJsonAsync<ApiResponse<ServiceModel>>(cancellationToken: ct);

        return result.Data ?? new ServiceModel();
    }


    public async Task<ServiceModel> CreateAsync(CreateServiceModel model, CancellationToken ct = default)
    {
        AttachAuthHeader();

        var res = await _http.PostAsJsonAsync("api/services", model, ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));
        
        var result = await res.Content.ReadFromJsonAsync<ApiResponse<ServiceModel>>(cancellationToken: ct);

        return result!.Data!;
    }
}