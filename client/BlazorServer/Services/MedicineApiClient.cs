using System.Net.Http.Headers;
using BlazorServer.Auth;
using BlazorServer.Models;

namespace BlazorServer.Services;

public class MedicineApiClient
{
    private readonly HttpClient _http;
    private readonly TokenProvider _tokenProvider;

    public MedicineApiClient(HttpClient http, TokenProvider tokenProvider)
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

    public async Task<List<MedicineModel>> GetMedicineAsync(CancellationToken ct = default)
    {
        AttachAuthHeader();

        var res = await _http.GetAsync("api/medicines", ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));

        var result = await res.Content.ReadFromJsonAsync<ApiResponse<List<MedicineModel>>>(cancellationToken: ct);

        return result?.Data ?? new List<MedicineModel>();
    }

    public async Task<MedicineModel> CreateAsync(CreateMedicinceModel model, CancellationToken ct = default)
    {
        AttachAuthHeader();

        var res = await _http.PostAsJsonAsync("api/medicines", model, ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));

        var result = await res.Content.ReadFromJsonAsync<ApiResponse<MedicineModel>>(cancellationToken: ct);

        return result!.Data!;
    }


    public async Task<List<MedicineModel>>SearchMedicinesAsync(string keyword, CancellationToken ct = default)
    {

        var url = $"api/medicines/search?keyword={Uri.EscapeDataString(keyword)}";

        var res = await _http.GetAsync(url, ct);

        if (!res.IsSuccessStatusCode)
                throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));

        var result = await res.Content.ReadFromJsonAsync<ApiResponse<List<MedicineModel>>>(cancellationToken: ct);

        return result.Data;
    }



    public async Task<List<LowStockMedicineModel>> GetLowStockAsync(CancellationToken ct = default)
    {
        var res = await _http.GetAsync("api/medicines/inventory", ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));

        var result = await res.Content.ReadFromJsonAsync<ApiResponse<List<LowStockMedicineModel>>>(cancellationToken: ct);

        return result.Data ?? new List<LowStockMedicineModel>();
    }
}