using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models
{
    // Lớp biểu diễn thực thể Nhóm hàng hóa trong siêu thị mini
    public class Category
    {
        // Mã định danh nhóm hàng (Khóa chính)
        public int CategoryId { get; set; }

        // Tên nhóm hàng (Bắt buộc, từ 2 đến 100 ký tự)
        [Required(ErrorMessage = "Tên nhóm hàng không được để trống!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên nhóm hàng phải từ 2 đến 100 ký tự!")]
        public string CategoryName { get; set; } = string.Empty;

        // Mô tả chi tiết về nhóm hàng (Có thể để trống, tối đa 250 ký tự)
        [StringLength(250, ErrorMessage = "Mô tả nhóm hàng không được vượt quá 250 ký tự!")]
        public string? Description { get; set; }
    }
}
