
using BlazorServer.Auth;
using Microsoft.AspNetCore.Components.Authorization;
using BlazorServer.Pages;
using BlazorServer.Services;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();// đăng ký dịch vụ

// --- MudBlazor ---
builder.Services.AddMudServices();

// --- Xác thực phía client (JWT lưu ở ProtectedLocalStorage) ---
builder.Services.AddScoped<TokenProvider>();
builder.Services.AddScoped<JwtAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<JwtAuthenticationStateProvider>()); //sử dụng JwtAuthenticationStateProvider làm bộ cung cấp trạng thái Login của user

builder.Services.AddAuthorizationCore(); // phân quyền
builder.Services.AddCascadingAuthenticationState();// truyền dữ liệu từ component cha ->>> con


// --- HttpClient gọi Web API ---
/*
    Bearer token được đính kèm trực tiếp trong từng typed client (đọc từ TokenProvider), không dùng DelegatingHandler vì IHttpClientFactory tạo handler pipeline từ một DI scope riêng (không phải scope của circuit Blazor Server hiện tại) nên không thể lấy đúng TokenProvider (Scoped) của người dùng đang đăng nhập.
*/
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5220/";
builder.Services.AddHttpClient<AuthApiClient>(c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient<AppointmentApiClient>(c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient<UserApiClient>(c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient<InvoiceApiClient>(c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient<PatientApiClient>(c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient<MedicalRecordApiClient>(c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient<PaymentApiClient>(c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient<MedicineApiClient>(c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient<DoctorApiClient>(c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient<ServiceApiClient>(c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient<SpecialtyApiClient>(c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient<ReportApiClient>(c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient<OrderApiClient>(c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient<ServiceResultApiClient>(c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient<PrescriptionApiClient>(c => c.BaseAddress = new Uri(apiBaseUrl));





var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.UseAntiforgery(); // chống giả mạo

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode() // đăng ký endpoint và render mode
    /*
        Xác thực/uỷ quyền do AuthorizeRouteView xử lý phía client (token JWT ở ProtectedLocalStorage,
        server không đọc được lúc SSR). 
    */
    .AllowAnonymous(); 
    // .RequireAuthorization();
app.Run();
