using System.Net.Http.Headers;
using BlazorServer.Auth;
using BlazorServer.Models;

namespace BlazorServer.Services;

public class ReportApiClient
{
    private readonly HttpClient _http;

    private readonly TokenProvider _tokenProvider;
    public ReportApiClient(HttpClient http, TokenProvider tokenProvider)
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

    public async Task<ReportOverviewModel> GetOverviewAsync(string period, DateTime fromDate, DateTime toDate, int? branchId, CancellationToken ct = default)
    {
        AttachAuthHeader();

        var url =   $"api/reports/overview" +
                    $"?period={period}" +
                    $"&fromDate={fromDate:yyyy-MM-dd}" +
                    $"&toDate={toDate:yyyy-MM-dd}";
        
        if (branchId.HasValue)
            url += $"%branchId={branchId.Value}";

        var res = await _http.GetAsync(url, ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));

        var result = await res.Content.ReadFromJsonAsync<ApiResponse<ReportOverviewModel>>(cancellationToken: ct);

        return result?.Data;    
    }
}