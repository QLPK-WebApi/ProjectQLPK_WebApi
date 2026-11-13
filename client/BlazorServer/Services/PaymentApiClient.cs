using System.Net.Http.Headers;
using BlazorServer.Auth;
using BlazorServer.Models;

namespace BlazorServer.Services;


public class PaymentApiClient
{
    private readonly HttpClient _http;
    private readonly TokenProvider _tokenProvider;

    public PaymentApiClient(HttpClient http, TokenProvider tokenProvider)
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

    public async Task<PaymentModel?> CreatePaymentAsync(CreatePaymentModel model, CancellationToken ct = default)
    {
        var res = await _http.PostAsJsonAsync("api/payment/create", model, ct);

        if(!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));
        
        var created = await res.Content.ReadFromJsonAsync<ApiResponse<PaymentModel>>(cancellationToken: ct);

        return created?.Data;
    }
}