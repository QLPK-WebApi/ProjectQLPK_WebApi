using System.Net.Http.Headers;
using BlazorServer.Auth;
using BlazorServer.Models;
namespace BlazorServer.Services;

public class UserApiClient
{
    private readonly HttpClient _http;
    private readonly TokenProvider _tokenProvider;


    public UserApiClient(HttpClient http, TokenProvider tokenProvider)
    {
        _http = http;
        _tokenProvider = tokenProvider;
    }

    private void AttachAuthHeader()
    {
        _http.DefaultRequestHeaders.Authorization = string.IsNullOrWhiteSpace(_tokenProvider.Token)
            ? null 
            : new AuthenticationHeaderValue("Bearer",_tokenProvider.Token);
    }

    public async Task<PagedResult<UserModel>> GetPagedAsync(int PageIndex, int PageSize, string? keyword, CancellationToken ct = default)
    {
        AttachAuthHeader();
        var url = $"api/users?pageIndex={PageIndex}&pageSize={PageSize}";

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            url += $"&keyword={Uri.EscapeDataString(keyword)}";
        }
        
        var res = await _http.GetAsync(url, ct);
        var auth = _http.DefaultRequestHeaders.Authorization;

        if (!res.IsSuccessStatusCode)
        {
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));
        }

        var body = await res.Content.ReadFromJsonAsync<ApiResponse<PagedResult<UserModel>>>(cancellationToken: ct);
        return body!.Data ?? new PagedResult<UserModel>();
    }


    public async Task<UserModel> CreateAsync(CreateUserModel model, CancellationToken ct = default)
    {
        AttachAuthHeader();
        var res = await _http.PostAsJsonAsync("api/users/create", model, ct);
        if(!res.IsSuccessStatusCode)
        {
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));
        }

        var body = await res.Content.ReadFromJsonAsync<ApiResponse<UserModel>>(cancellationToken: ct);
        return body!.Data!;
    }
    
    
    
    public async Task ChangeRoleAsync(int userId, string roleName, CancellationToken ct = default)
    {
        AttachAuthHeader();
        Console.WriteLine($"UserId: {userId}");
        Console.WriteLine($"RoleName gửi lên: [{roleName}]");
        var res = await _http.PutAsJsonAsync(
            $"api/users/{userId}/role", new{ roleName = roleName }, ct);

        if (!res.IsSuccessStatusCode)
        {
            throw new ApiException(await AuthApiClient.ReadMessageAsync(res, ct));
        }
    }




    public async Task<UserDetailModel?> GetUserDetailAsync(int userId, CancellationToken ct = default)
    {
        AttachAuthHeader();
        var user = await _http.GetAsync($"api/users/{userId}", ct);

        if(!user.IsSuccessStatusCode)
            throw new ApiException(await AuthApiClient.ReadMessageAsync(user, ct));
        
        var res = await user.Content.ReadFromJsonAsync<ApiResponse<UserDetailModel>>(cancellationToken: ct);
        return res?.Data;
    }


}