using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
    /// <summary>
    /// Thực thể quản lý khách hàng thân thiết và điểm thưởng tích lũy tại Bách hóa Mini Hồng Phát
    /// Ánh xạ tương ứng với bảng [Customers] trong SQL Server
    /// </summary>
    [Table("Customers")]
    public class Customer
    {
        // 1. Khóa chính tự tăng IDENTITY(1,1)
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerId { get; set; }

        // 2. Họ và tên khách hàng (NVARCHAR(100), Bắt buộc)
        [Required(ErrorMessage = "Họ và tên khách hàng không được để trống!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên khách hàng phải từ 2 đến 100 ký tự!")]
        public string CustomerName { get; set; } = string.Empty;

        // 3. Số điện thoại định danh khách hàng (VARCHAR(15), Duy nhất, 10 số bắt đầu bằng 0)
        [Required(ErrorMessage = "Số điện thoại không được để trống!")]
        [StringLength(15, ErrorMessage = "Số điện thoại không vượt quá 15 ký tự!")]
        [Column(TypeName = "varchar(15)")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0!")]
        public string PhoneNumber { get; set; } = string.Empty;

        // 4. Địa chỉ khách hàng (NVARCHAR(200), Cho phép null)
        [StringLength(200, ErrorMessage = "Địa chỉ không được vượt quá 200 ký tự!")]
        public string? Address { get; set; }

        // 5. Điểm thưởng tích lũy (Mặc định là 0)
        [Range(0, 1000000, ErrorMessage = "Điểm tích lũy phải là số nguyên không âm!")]
        public int RewardPoints { get; set; } = 0;

        // 6. Hạng thẻ thành viên: Chuẩn, Bạc, Vàng, Bạch Kim (NVARCHAR(50))
        [StringLength(50)]
        public string MembershipRank { get; set; } = "Chuẩn";

        // Thuộc tính điều hướng: Một khách hàng có thể có nhiều hóa đơn mua hàng
        [JsonIgnore]
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
