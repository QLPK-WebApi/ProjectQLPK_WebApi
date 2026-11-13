using System.IO.Pipelines;
using Microsoft.VisualBasic;

namespace App_QLPK.Application.Common;


/// <summary>
///     Phân trang dùng chung cho tất cả API danh sách.
/// </summary>
public class PagedResult<T>
{
    public IReadOnlyList<T> Items {get;init;} = Array.Empty<T>();   //  default is empty array (mặc định là mảng rỗng)

    /*
        IReadOnlyList : chỉ đọc, không cho Add, Remove ,...

        <T> can be used for all data types (dùng cho mọi kiểu dữ liệu) : Patient , Doctor , Appointment, ...

        init : only set during initialization and can't be changed afterward (chỉ được gán giá trị khi khởi tạo , sau đó không sửa được)
        
    */

    public int PageIndex { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }

    public int TotalPages => PageSize <= 0 ? 0 :
    (int)Math.Ceiling(TotalCount / (double)PageSize);
    /*
        tính tổng số trang cần có để chứa dữ liệu (nếu PageSize <= 0 thì trả về 0 , ngược lại -> chạy phần phía sau)

        Math.Ceiling : làm tròn lên (3.2 -> 4)
        Math.Floor  : làm tròn xuống (3.2 -> 3)
    */
    public bool HasPrevious => PageIndex > 1 ;  // điều kiện để có trang trước
    public bool HasNext => PageIndex < TotalPages; // điều kiện để có trang sau

    
}

