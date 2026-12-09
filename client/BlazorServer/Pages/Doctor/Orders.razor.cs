using BlazorServer.Models;
using BlazorServer.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorServer.Pages.Doctor;

public partial class Orders
{
    [Parameter]
    public int PatientId {get;set;}


    [Inject] ServiceApiClient ServiceApi { get; set; } = default!;

    [Inject] OrderApiClient OrderApi {get;set;} = default!;

    [Inject] ServiceResultApiClient ResultApi {get;set;} = default!;
    private List<ServiceModel> Services = new();

    private List<TestResultModel> Result = new();

    private ServiceOrderModel? Order;


    private string? _error;
    private string _message = "";

    private bool _sending;
    private bool _saving;
    private bool _loading;

    protected override async Task OnInitializedAsync()
    {
        await LoadAsync();
    }

    public async Task LoadAsync()
    {
        try
        {
            _error = null;
            _loading = true;

            Services = await ServiceApi.GetServiceAsync();
                                        
        }
        catch (ApiException ex) { _error = ex.Message; }
        catch { _error = "Không kết nối được tới API."; }

        finally { _loading = false; }



        
    }



    private async Task SendOrders()
    {
        var selectedServices = Services.Where(s => s.Selected).ToList();

        if (!selectedServices.Any())
        {
            _message = "Vui lòng chọn ít nhất một dịch vụ!";
            return;
        }
        _sending = true;
        _message = "";
        _error = null;

        try
        {
            var request = new CreateServiceOrderModel
            {
                PatientId = PatientId,

                ServiceIds = selectedServices
                            .Select(s => s.Id)
                            .ToList()
            };


            // Tạo phiếu chỉ định
            Order = await OrderApi.CreateOrderAsync(request);

            // Bỏ chọn sau khi tạo phiếu thành công
            foreach (var service in Services)
            {
                service.Selected = false;
            }

            _message = "Gửi chỉ định thành công";

        }
        catch (ApiException ex) {_error = ex.Message;}
        catch {_error = "Không thể gửi chỉ định";}

        finally { _sending = false; }
    }


    private async Task SaveResults()
    {
        if (Result == null || !Result.Any())
        {
            _message = "Chưa có kết quả xét nghiệm!";
            return;
        }

        
        foreach (var item in Result)
        {
            if (string.IsNullOrWhiteSpace(item.Value))
            {
                _message = $"Vui lòng nhập kết quả cho {item.Name}";
                return;
            }
        }
        _saving = true;
        _message = "";
        _error = null;


        try
        {
            var request = new SaveTestResultModel
            {
                OrderDetailId = Order?.Id ?? 0,

                Results = Result.Select(x => new TestResultModel
                {
                    Id = x.Id,
                    ServiceOrderId = Order?.Id ?? 0,
                    Name = x.Name,
                    Value = x.Value,
                    Reference = x.Reference,
                    IsAbnormal = x.IsAbnormal
                }).ToList()
            };

            await ResultApi.SaveTestResultAsync(request);
            _message = "Lưu kết quả xét nghiệm thành công!";
        }
        catch (ApiException ex) {_error = ex.Message;}
        catch {_error = "Không thể lưu kết quả";}

        finally {_saving = false;}
    }
}