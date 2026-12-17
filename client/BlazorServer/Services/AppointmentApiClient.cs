
using System.Net.Http.Headers;
using BlazorServer.Auth;
using BlazorServer.Models;

namespace BlazorServer.Services;

public class AppointmentApiClient
{
    private readonly HttpClient _http;
    private readonly TokenProvider _tokenProvider;

    public AppointmentApiClient(HttpClient http, TokenProvider tokenProvider)
    {
        _http = http;
        _tokenProvider = tokenProvider;
    }

    // Đính kèm Bearer token ngay trước mỗi request (đọc TokenProvider của circuit hiện tại).
    private void AttachAuthHeader()
    {
        _http.DefaultRequestHeaders.Authorization = string.IsNullOrWhiteSpace(_tokenProvider.Token) 
            ? null 
            : new AuthenticationHeaderValue("Bearer", _tokenProvider.Token);
    }


    public async Task<PagedResult<AppointmentModel>> GetPagedAsync(int PageIndex, int PageSize, string? keyword, CancellationToken ct = default)
    {
        AttachAuthHeader();
        var url = $"api/appointments?pageIndex={PageIndex}&pageSize={PageSize}";

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            url += $"&keyword={Uri.EscapeDataString(keyword)}";
            // Uri.EscapDataString -> mã hóa chuỗi
        }

        var res = await _http.GetAsync(url, ct); // sending to backend
        if (!res.IsSuccessStatusCode)
        {
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));
        }

        var body = await res.Content.ReadFromJsonAsync<ApiResponse<PagedResult<AppointmentModel>>>(cancellationToken: ct);
            
        return body!.Data ?? new PagedResult<AppointmentModel>();
    }


    public async Task<AppointmentModel> CreateAsync (CreateAppointmentModel model, CancellationToken ct = default)
    {
        AttachAuthHeader();
        var res = await _http.PostAsJsonAsync("api/appointments", model, ct);
        if (!res.IsSuccessStatusCode)
        {
            throw new ApiException (await AuthApiClient.ReadMessageAsync(res, ct));
        }

        var body = await res.Content.ReadFromJsonAsync<ApiResponse<AppointmentModel>>(cancellationToken: ct);
        
        return body!.Data!;
    }

    



    public async Task ChangeStatusAsync(int id, string status, string? cancelReason, CancellationToken ct = default)
    {
        AttachAuthHeader();
        var res = await _http.PutAsJsonAsync($"api/appointments/{id}/status", new { Status = status, CancelReason = cancelReason }, ct);

        if (!res.IsSuccessStatusCode)
        {
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));
        }
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        AttachAuthHeader();
        var res = await _http.DeleteAsync($"api/appointments/{id}", ct);

        if (!res.IsSuccessStatusCode)
        {
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));
        }
    }


    public async Task<List<AppointmentModel>> GetAppointmentAsync(CancellationToken ct = default)
    {
        AttachAuthHeader();

        var result = await _http.GetAsync($"api/appointments", ct);

        if (!result.IsSuccessStatusCode)
        {
            throw new ApiException(await AuthApiClient.ReadMessageAsync(result,ct));
        }

        var res = await result.Content.ReadFromJsonAsync<ApiResponse<List<AppointmentModel>>>(cancellationToken: ct);

        return res!.Data!;
    }



    public async Task<List<AppointmentModel>> GetByDateAsync(DateTime date, CancellationToken ct = default)
    {
        AttachAuthHeader();
        var appointment = await _http.GetAsync($"api/appointments/by-date?date={date:yyyy-MM-dd}");

        if (!appointment.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(appointment, ct));

        var res = await appointment.Content.ReadFromJsonAsync<ApiResponse<List<AppointmentModel>>>(cancellationToken: ct);

        return res.Data ?? new List<AppointmentModel>();

    }

    public async Task<bool> AcceptAsync(int id, CancellationToken ct = default)
    {
        var res = await _http.PutAsync($"api/appointments/{id}/accept", null, ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));
        
        return true;
    }
    
    
    public async Task<bool> CompleteAsync(int id, CancellationToken ct = default)
    {
        var res = await _http.PutAsync($"api/appointments/{id}/complete", null, ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));
        
        return true;
    }
    
    
    public async Task<bool> CancelAsync(int id, CancellationToken ct = default)
    {
        var res = await _http.DeleteAsync($"api/appointments/{id}", ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));
        
        return true;
    }


    // Hiển thị khung giờ trống cho bệnh nhân đang Login
    public async Task<List<AvailableSlotModel>> GetAvailableSlotsAsync(string doctorName, DateTime date, CancellationToken ct = default)
    {
        var url = $"api/appointments/available-slots?doctorId={doctorName}&date={date:yyyy-MM-dd}";

        var res = await _http.GetAsync(url, ct);

        if (!res.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));

        var result = await res.Content.ReadFromJsonAsync<ApiResponse<List<AvailableSlotModel>>>(cancellationToken: ct);

        return result?.Data ?? new List<AvailableSlotModel>();
    }

}





    
