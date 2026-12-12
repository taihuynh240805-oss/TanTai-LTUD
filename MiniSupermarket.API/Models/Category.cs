using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
    /// <summary>
    /// Thực thể phân loại nhóm ngành hàng trong Bách hóa Mini Hồng Phát
    /// Ánh xạ tương ứng với bảng [Categories] trong SQL Server
    /// </summary>
    [Table("Categories")]
    public class Category
    {
        // 1. Khóa chính tự tăng IDENTITY(1,1)
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CategoryId { get; set; }

        // 2. Tên nhóm hàng: Bắt buộc, từ 2 đến 100 ký tự
        [Required(ErrorMessage = "Tên nhóm hàng không được để trống!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên nhóm hàng phải từ 2 đến 100 ký tự!")]
        public string CategoryName { get; set; } = string.Empty;

        // 3. Mô tả chi tiết nhóm hàng (Cho phép null)
        [StringLength(255, ErrorMessage = "Mô tả nhóm hàng không được vượt quá 255 ký tự!")]
        public string? Description { get; set; }

        // Quan hệ 1 - N: Một danh mục có nhiều sản phẩm
        // [JsonIgnore] tránh lỗi lặp vòng vô tận (Circular Reference) khi serialize JSON
        [JsonIgnore]
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
