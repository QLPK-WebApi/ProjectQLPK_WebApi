using System.Net.Http.Headers;
using BlazorServer.Auth;
using BlazorServer.Models;

namespace BlazorServer.Services;

public class OrderApiClient
{
    private readonly HttpClient _http;
    private readonly TokenProvider _tokenProvider;


    public OrderApiClient(HttpClient http, TokenProvider tokenProvider)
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

    public async Task<ServiceOrderModel> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var order = await _http.GetAsync($"api/service-orders/{id}", ct);

        if (!order.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(order, ct));

        var result = await order.Content.ReadFromJsonAsync<ApiResponse<ServiceOrderModel>>(cancellationToken: ct);

        return result.Data ?? throw new ApiException("Không tìm thấy phiếu chỉ định.");
    }


    public async Task<ServiceOrderModel> CreateOrderAsync(CreateServiceOrderModel model, CancellationToken ct = default)
    {
        AttachAuthHeader();

        var order = await _http.PostAsJsonAsync("api/service-orders", model, ct);

        if (!order.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(order, ct));

        var created = await order.Content.ReadFromJsonAsync<ApiResponse<ServiceOrderModel>>(cancellationToken: ct);


        return created?.Data ?? throw new ApiException("Không nhận được dữ liệu phiếu chỉ định");
    }


    public async Task<TestResultModel> GetResultAsync(int orderId, CancellationToken ct = default)
    {
        var res = await _http.GetAsync($"api/test-results/order/{orderId}", ct);

        if(!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));
        
        var result = await res.Content.ReadFromJsonAsync<ApiResponse<TestResultModel>>(cancellationToken: ct);

        return  result.Data ?? new TestResultModel();
    }


    public async Task UpdateStatusAsync(int id, string status, CancellationToken ct = default)
    {
        AttachAuthHeader();

        var res = await _http.PutAsJsonAsync($"api/service-orders/{id}/status", new { Status = status }, ct);

        if(!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));

    }

    public async Task CancelAsync(int id, CancellationToken ct = default)
    {
        AttachAuthHeader();

        var res = await _http.PostAsync($"api/service-orders/{id}", null, ct);

        if(!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));
        
    }
}