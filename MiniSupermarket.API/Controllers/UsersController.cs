using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/users
    [ApiController]
    [Authorize(Roles = "Admin")] // Chỉ Quản trị viên mới được phép quản lý tài khoản nhân viên
    public class UsersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public UsersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. Lấy danh sách toàn bộ tài khoản nhân viên (GET /api/users)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users
                .AsNoTracking()
                .Select(u => new
                {
                    Id = u.UserId,
                    u.UserId,
                    u.Username,
                    u.FullName,
                    u.Role,
                    u.IsActive
                })
                .ToListAsync();

            return Ok(users);
        }

        // 2. Tạo tài khoản nhân viên mới (POST /api/users)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Tên đăng nhập và mật khẩu không được để trống!" });
            }

            string cleanUsername = request.Username.Trim();
            bool exists = await _context.Users.AnyAsync(u => u.Username == cleanUsername);
            if (exists)
            {
                return Conflict(new { message = "Tên đăng nhập này đã tồn tại trong hệ thống!" });
            }

            string validRole = string.IsNullOrWhiteSpace(request.Role) ? "Cashier" : request.Role.Trim();
            var newUser = new User
            {
                Username = cleanUsername,
                PasswordHash = request.Password.Trim(),
                FullName = string.IsNullOrWhiteSpace(request.FullName) ? cleanUsername : request.FullName.Trim(),
                Role = validRole,
                IsActive = true
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Id = newUser.UserId,
                newUser.UserId,
                newUser.Username,
                newUser.FullName,
                newUser.Role,
                newUser.IsActive
            });
        }

        // 3. Đặt lại mật khẩu cho nhân viên (PUT /api/users/{id}/reset-password)
        [HttpPut("{id}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordRequestDto request)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản nhân viên!" });
            }

            string newPass = string.IsNullOrWhiteSpace(request.NewPassword) ? "123456" : request.NewPassword.Trim();
            user.PasswordHash = newPass;
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Đã đặt lại mật khẩu cho tài khoản '{user.Username}' thành công!" });
        }

        // 4. Khóa / Mở khóa tài khoản nhân viên (PUT /api/users/{id}/toggle-lock)
        [HttpPut("{id}/toggle-lock")]
        public async Task<IActionResult> ToggleLock(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản nhân viên!" });
            }

            // Không cho phép tự khóa tài khoản đang đăng nhập
            var currentUsername = User.Identity?.Name;
            if (!string.IsNullOrEmpty(currentUsername) && user.Username.Equals(currentUsername, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Không thể tự khóa tài khoản quản trị đang đăng nhập!" });
            }

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();

            string stateText = user.IsActive ? "Mở khóa" : "Khóa";
            return Ok(new { message = $"Đã {stateText} tài khoản '{user.Username}' thành công!", isActive = user.IsActive });
        }
    }

    public class CreateUserRequestDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Cashier";
    }

    public class ResetPasswordRequestDto
    {
        public string NewPassword { get; set; } = "123456";
    }
}
