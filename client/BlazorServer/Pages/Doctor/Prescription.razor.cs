using BlazorServer.Models;

namespace BlazorServer.Pages.Doctor;

public partial class Prescription
{
    private PatientModel SelectedPatient = new();
    private PrescriptionModel Prescriptions = new();
    private List<MedicineModel> Catalog = new();
    private List<PrescriptionDetailModel> Medicines = new();

    private string SearchMedicine = string.Empty;
    private string DoctorNote = string.Empty;
    private string Message = "";
    private bool _loading;
    private bool _saving;



    protected override void OnInitialized()
    {
        // Khởi tạo dữ liệu màn hình
        SelectedPatient = new PatientModel
        {
            Id = 1,
            PatientCode = "BN-001",
            FullName = "Nguyễn Thị Lan",
            Gender = "Nữ",
            DateOfBirth = new DateTime(1992, 5, 10)
        };

        Medicines = new List<PrescriptionDetailModel>
        {
            new()
            {
                MedicineId = 1,
                MedicineName = "Paracetamol-500mg",
                Dosage = "1 viên x 3 lần/ngày",
                Quantity = 15,
                Instruction = "Uống sau ăn"
            },
            new()
            {
                MedicineId = 2,
                MedicineName = "Betaserc",
                Dosage = "1 viên x 2 lần/ngày",
                Quantity = 10,
                Instruction = "Uống sáng-chiều, sau ăn"
            }
        };
    }

    private void AddMedicine()
    {
        if (string.IsNullOrWhiteSpace(SearchMedicine))
        {
            Message = "Vui lòng nhập tên thuốc!";
            return;
        }

        var medicine = Catalog.FirstOrDefault(m => m.Name.Contains(SearchMedicine, StringComparison.OrdinalIgnoreCase));
        if (medicine == null)
        {
            Message = "Không tìm thấy thuốc trong danh mục!";
            return;
        }
        if (Medicines.Any(m => m.MedicineId == medicine.Id))
        {
            Message = "Thuốc đã có trong đơn!";
            return;
        }

        Medicines.Add(new PrescriptionDetailModel
        {
            MedicineId = medicine.Id,
            MedicineName = medicine.Name,
            Dosage = "",
            Instruction = ""
        });

        SearchMedicine = "";
        Message = "";
    }

    private void RemoveMedicine(PrescriptionDetailModel medicine)
    {
        Medicines.Remove(medicine);
    }


    private bool ValidateMedicines()
    {
        if (Medicines.Count == 0)
        {
            Message = "Vui lòng thêm ít nhất một loại thuốc!";
            return false;
        }
        foreach (var item in Medicines)
        {
            if (item.Quantity <= 0)
            {
                Message = $"Số lượng {item.MedicineName} không hợp lệ!";
                return false;
            }

            if (string.IsNullOrWhiteSpace(item.Dosage))
            {
                Message = $"Vui lòng nhập liều dùng của {item.MedicineName}!";
                return false;
            }
        }

        return true;
    }
    private void SaveDraft()
    {
        // Lưu nháp
        if (!ValidateMedicines())
            return;

        Prescriptions = new PrescriptionModel
        {
            PatientId = SelectedPatient.Id,
            PatientName = SelectedPatient.FullName,
            PrecriptionDate = DateTime.Now,
            Details = Medicines.ToList(),
            Status = "Draft"
        };

        Message = "Đã tạo dữ liệu đơn thuốc nháp!";
    }

    private void SaveAndPrint()
    {
        // Lưu đơn và in đơn
        if (!ValidateMedicines())
            return;

        Prescriptions = new PrescriptionModel
        {
            PatientId = SelectedPatient.Id,
            PatientName = SelectedPatient.FullName,
            PrecriptionDate = DateTime.Now,
            Details = Medicines.ToList(),
            Status = "Completed"
        };

        Message = "Đơn thuốc đã được chuẩn bị để in!";
    }
}