using BlazorServer.Models;

namespace BlazorServer.Pages.Doctor;

public partial class Orders
{
    private List<ServiceModel> Services = new();

    private List<TestResultModel> Result = new();

    private ServiceOrderModel Order = new();

    private List<TestResultModel> SavedResults = new(); // Lưu tạm kết quả

    private string Message = "";
    private bool _sending;
    private bool _saving;


    protected override void OnInitialized()
    {
        // Khởi tạo dữ liệu mẫu
        Services = new List<ServiceModel>
        {
            new ()
            {
                Id = 1,
                Code = "DV001",
                Name = "Công thức máu",
                Category = "Xét nghiệm",
                Price = 156000,
                Selected = true
            },

            new ()
            {
                Id = 2,
                Code = "DV002",
                Name = "Đường huyết lúc đói",
                Category = "Xét nghiệm",
                Price = 100000,
                Selected = true
            },

            new ()
            {
                Id = 3,
                Code = "DV003",
                Name = "X-quang ngực thẳng",
                Category = "Chuẩn đoán hình ảnh",
                Price = 120000,
                Selected = false
            },

            new ()
            {
                Id = 4,
                Code = "DV004",
                Name = "Siêu âm ổ bụng",
                Category = "Chuẩn đoán hình ảnh",
                Price = 200000,
                Selected = false
            },

            new ()
            {
                Id = 5,
                Code = "DV005",
                Name = "Điện tim (ECG)",
                Category = "Thăm dò chức năng",
                Price = 85000,
                Selected = false
            }
        };


        Result = new List<TestResultModel>
        {
            new ()
            {
                Id = 1,
                Name = "Hồng cầu (RBC)",
                Value = "4.6 T/L",
                Reference = "4.2 – 5.4 T/L",
                IsAbnormal = false
            },

            new ()
            {
                Id = 2,
                Name = "Bạch cầu (WBC)",
                Value = "7.1 G/L",
                Reference = "4.0 – 10.0 G/L",
                IsAbnormal = false
            },

            new ()
            {
                Id = 3,
                Name = "Đường huyết lúc đói",
                Value = "7.8 mmol/L",
                Reference = "3.9 – 6.4 mmol/L",
                IsAbnormal = true
            },

            new ()
            {
                Id = 4,
                Name = "Tiểu cầu (PLT)",
                Value = "240 G/L",
                Reference = "150 – 400 G/L",
                IsAbnormal = false
            }
    };
    }


    private void SendOrders()
    {
        var selectedServices = Services.Where(s => s.Selected).ToList();

        if (!selectedServices.Any())
        {
            Message = "Vui lòng chọn ít nhất một dịch vụ!";
            return;
        }
        _sending = true;
        Message = "";

        try
        {
            Order = new ServiceOrderModel
            {
                Id = 1,
                OrderCode = "CD001",
                PatientId = 1,
                PatientName = "Nguyễn Thị Lan",
                DoctorId = 1,
                DoctorName = "BS Nguyễn Văn Hoàng",
                OrderDate = DateTime.Now,

                Services = selectedServices.Select(s => new ServiceModel
                {
                    Id = s.Id,
                    Code = s.Code,
                    Name = s.Name,
                    Category = s.Category,
                    Price = s.Price,
                    Selected = true
                }).ToList(),

                Status = "Sent"
            };

            Message = $"Đã gửi {selectedServices.Count} dịch vụ thành công!";

        }
        finally { _sending = false; }
    }


    private void SaveResults()
    {
        // Lưu kết quả xét nghiệm

        if (!Result.Any())
        {
            Message = "Chưa có kết quả xét nghiệm!";
            return;
        }

        foreach (var item in Result)
        {
            if (string.IsNullOrWhiteSpace(item.Value))
            {
                Message = $"Vui lòng nhập kết quả cho {item.Name}!";
                return;
            }
        }

        _saving = true;
        Message = "";

        try
        {
            SavedResults = Result.Select(x => new TestResultModel
            {
                Id = x.Id,
                Name = x.Name,
                Value = x.Value,
                Reference = x.Reference,
                IsAbnormal = x.IsAbnormal
            }).ToList();

            Message = "Lưu kết quả xét nghiệm thành công!";
        }
        finally { _saving = false; }
    }
}