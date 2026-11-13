using BlazorServer.Models;
using BlazorServer.Services;
using MudBlazor;

namespace BlazorServer.Pages.Patient;

public partial class Payments
{
    private List<InvoiceModel> _invoices = new();
    private List<InvoiceDetailModel> _invoiceDetails = new();

    private InvoiceModel? _selectedInvoice;
    private bool _loading;
    private string? _error;


    protected override async Task OnInitializedAsync()
    {
        await LoadInvoices();
        // Khởi tạo dữ liệu màn hình (chưa hiện thực).
    }

    private async Task LoadInvoices()
    {
        _loading = true;
        _error = null;

        try
        {
            _invoices = await InvoiceApi.GetInvoicesAsync();
        }
        catch (ApiException ex) { _error = ex.Message; }
        catch { _error = "Không kết nối được tới API;"; }

        finally { _loading = false; }
    }

    // Chọn hóa đơn và lấy chi tiết
    private async Task ViewInvoice(InvoiceModel invoice)
    {
        _selectedInvoice = invoice;
        _invoiceDetails.Clear();

        _loading = true;
        _error = null;
        try
        {
            _invoiceDetails = await InvoiceApi.GetInvoiceDetailsAsync(invoice.Id);
        }
        catch (ApiException ex) { _error = ex.Message; }
        catch { _error = "Không kết nối được tới API."; }

        finally { _loading = false; }
    }


    private PaymentMethod _paymentMethod = PaymentMethod.QR;
    private bool _isPaying;
    private void SelectPaymentMethod(PaymentMethod method)
    {
        _paymentMethod = method;
    }

    private Variant GetPaymentVariant(PaymentMethod method)
    {
        return _paymentMethod == method
            ? Variant.Filled
            : Variant.Outlined;
    }

    private async Task PayOnline()
    {
        if (_selectedInvoice == null || _isPaying)
            return;

        _isPaying = true;
        _error = null;

        try
        {
            var url = await PaymentApi.CreatePaymentAsync(
                new CreatePaymentModel
                {
                    InvoiceId = _selectedInvoice.Id,
                    PaymentMethod = _paymentMethod.ToString(),
                    PaymentTime = DateTime.Now
                });
            if (!string.IsNullOrEmpty(url?.PaymentUrl))
                NavigationManager.NavigateTo(url.PaymentUrl, true);

            else _error = "Không nhận được đường dẫn thanh toán.";

        }
        catch (ApiException ex) { _error = ex.Message; }

        finally { _isPaying = false; }
    }
    public enum PaymentMethod
    {
        Card,
        Wallet,
        QR
    }
}