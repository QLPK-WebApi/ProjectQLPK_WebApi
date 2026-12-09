using System.Net.Http.Headers;
using BlazorServer.Auth;
using BlazorServer.Models;

namespace BlazorServer.Services;


public class ServiceResultApiClient
{
    private readonly HttpClient _http;
    private readonly TokenProvider _tokenProvider;

    public ServiceResultApiClient(HttpClient http, TokenProvider tokenProvider)
    {
        _http = http;
        _tokenProvider = tokenProvider;
    }

    // public void AttachAuthHeader()
    // {
    //     _http.DefaultRequestHeaders.Authorization = string.IsNullOrEmpty(_tokenProvider.Token)
    //         ? null
    //         : new AuthenticationHeaderValue("Bearer", _tokenProvider.Token);
    // }


    public async Task SaveTestResultAsync(SaveTestResultModel model, CancellationToken ct = default)
    {
        var res = await _http.PutAsJsonAsync("api/service-results/save", model, ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));
    }
}