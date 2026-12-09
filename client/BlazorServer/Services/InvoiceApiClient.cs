using System.Net.Http.Headers;
using BlazorServer.Auth;
using BlazorServer.Models;

namespace BlazorServer.Services;


public class InvoiceApiClient
{
    private readonly HttpClient _http;
    private readonly TokenProvider _tokenProvider;

    public InvoiceApiClient(HttpClient http, TokenProvider tokenProvider)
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

    public async Task<List<InvoiceModel>> GetInvoicesAsync(CancellationToken ct = default)
    {
        AttachAuthHeader();

        var res = await _http.GetAsync("api/invoices", ct);
        
        if (!res.IsSuccessStatusCode)
        {
            throw new ApiException (await AuthApiClient.ReadMessageAsync(res, ct));
        }

        var result = await res.Content.ReadFromJsonAsync<ApiResponse<List<InvoiceModel>>>(cancellationToken: ct);

        return result?.Data ?? new List<InvoiceModel>();
    }

    public async Task<InvoiceModel> CreateAsync(CreateInvoiceModel model, CancellationToken ct = default)
    {
        AttachAuthHeader();
        
        var created = await _http.PostAsJsonAsync("api/invoices",model, ct);

        if(!created.IsSuccessStatusCode)
        {
            throw new ApiException (await AuthApiClient.ReadMessageAsync(created, ct));
        }

        var res = await created.Content.ReadFromJsonAsync<ApiResponse<InvoiceModel>>(cancellationToken: ct);

        return res!.Data!;
    }


    public async Task<List<InvoiceDetailModel>>GetInvoiceDetailsAsync(int id, CancellationToken ct = default)
    {
        AttachAuthHeader();

        var res = await _http.GetAsync($"api/invoices/{id}", ct);

        if(!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res,ct));
        
        var result = await res.Content.ReadFromJsonAsync<ApiResponse<List<InvoiceDetailModel>>>(cancellationToken:ct);

        return result?.Data ?? new List<InvoiceDetailModel>();
    }

    public async Task ConfirmPaymentAsync(int id, CancellationToken ct = default)
    {
        AttachAuthHeader();

        var res = await _http.PutAsync($"api/invoices/{id}/confirm-payment",null, ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res,ct));

    }

    public async Task<InvoiceDetailModel> GetInvoiceDetailAsync(int id, CancellationToken ct = default)
    {
        AttachAuthHeader();

        var res = await _http.GetAsync($"api/invoices/{id}", ct);

        if(!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));
        
        var result = await res.Content.ReadFromJsonAsync<ApiResponse<InvoiceDetailModel>>(cancellationToken: ct);

        return result?.Data ?? new(); 
    }
    
}