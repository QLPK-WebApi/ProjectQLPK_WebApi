using System.Net.Http.Headers;
using BlazorServer.Auth;
using BlazorServer.Models;

namespace BlazorServer.Services;

public class SpecialtyApiClient
{
    private readonly HttpClient _http;
    private readonly TokenProvider _tokenProvider;

    public SpecialtyApiClient(HttpClient http, TokenProvider tokenProvider)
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

    public async Task<List<SpecialtyModel>> GetSpecialtyAsync(CancellationToken ct = default)
    {
        AttachAuthHeader();

        var res = await _http.GetAsync("api/specialties", ct);
        
        if(!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));
        
        var result = await res.Content.ReadFromJsonAsync<ApiResponse<List<SpecialtyModel>>>(cancellationToken: ct);

        return result?.Data ?? new List<SpecialtyModel>();
    }

    public async Task<SpecialtyModel> CreateAsync(CreateSpecialtyModel model, CancellationToken ct = default)
    {
        AttachAuthHeader();

        var res = await _http.PostAsJsonAsync("api/specialties", model, ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));
        
        var result = await res.Content.ReadFromJsonAsync<ApiResponse<SpecialtyModel>>(cancellationToken: ct);

        return result!.Data! ;
    }
}