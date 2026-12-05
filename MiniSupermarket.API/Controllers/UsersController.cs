using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/users
    [ApiController]
    [Authorize(Roles = "Admin")] // Chỉ Admin mới được phép quản lý người dùng
    public class UsersController : ControllerBase
    {
        private static UserResponseDto ToDto(User user) => new()
        {
            UserId = user.UserId,
            Username = user.Username,
            FullName = user.FullName,
            Role = user.Role,
            IsActive = user.IsActive
        };

        private static bool IsValidRole(string role) =>
            role == "Admin" || role == "Cashier";

        // 1. READ: Lấy toàn bộ danh sách người dùng (GET /api/users)
        [HttpGet]
        public IActionResult GetAll()
        {
            var result = UserStore.Users.Select(ToDto).ToList();
            return Ok(result);
        }

        // 2. READ: Lấy chi tiết một người dùng theo ID (GET /api/users/{id})
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var user = UserStore.Users.FirstOrDefault(u => u.UserId == id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy người dùng!" });
            }

            return Ok(ToDto(user));
        }

        // 3. SEARCH: Tìm kiếm người dùng theo Username hoặc FullName (GET /api/users/search?keyword=...)
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm!" });
            }

            var result = UserStore.Users
                .Where(u => u.Username.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                         || u.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .Select(ToDto)
                .ToList();

            return Ok(result);
        }

        // 4. CREATE: Tạo mới người dùng (POST /api/users)
        [HttpPost]
        public IActionResult Create([FromBody] User newUser)
        {
            if (!IsValidRole(newUser.Role))
            {
                return BadRequest(new { message = "Vai trò chỉ được phép là Admin hoặc Cashier!" });
            }

            if (UserStore.Users.Any(u => u.Username.Equals(newUser.Username, StringComparison.OrdinalIgnoreCase)))
            {
                return Conflict(new { message = "Tên đăng nhập này đã tồn tại!" });
            }

            newUser.UserId = UserStore.Users.Count > 0 ? UserStore.Users.Max(u => u.UserId) + 1 : 1;
            UserStore.Users.Add(newUser);

            return CreatedAtAction(nameof(GetById), new { id = newUser.UserId }, ToDto(newUser));
        }

        // 5. UPDATE: Cập nhật thông tin người dùng (PUT /api/users/{id})
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UpdateUserDto dto)
        {
            var user = UserStore.Users.FirstOrDefault(u => u.UserId == id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy người dùng cần sửa!" });
            }

            if (!IsValidRole(dto.Role))
            {
                return BadRequest(new { message = "Vai trò chỉ được phép là Admin hoặc Cashier!" });
            }

            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                if (dto.Password.Length < 6)
                {
                    return BadRequest(new { message = "Mật khẩu phải từ 6 ký tự trở lên!" });
                }

                user.Password = dto.Password;
            }

            user.FullName = dto.FullName;
            user.Role = dto.Role;
            user.IsActive = dto.IsActive;

            return NoContent();
        }

        // 6. DELETE: Xóa người dùng theo ID (DELETE /api/users/{id})
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var user = UserStore.Users.FirstOrDefault(u => u.UserId == id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy người dùng cần xóa!" });
            }

            if (user.Username.Equals("admin", StringComparison.OrdinalIgnoreCase)
                || user.Username.Equals(User.Identity?.Name, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Không thể xóa tài khoản quản trị mặc định hoặc tài khoản đang đăng nhập!" });
            }

            UserStore.Users.Remove(user);
            return NoContent();
        }
    }

    // DTO trả về thông tin người dùng (ẩn Password)
    public class UserResponseDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    // DTO cập nhật thông tin người dùng (Password tùy chọn)
    public class UpdateUserDto
    {
        [Required(ErrorMessage = "Họ và tên không được để trống!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Họ tên phải từ 2 đến 100 ký tự!")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Cashier";

        public bool IsActive { get; set; } = true;

        public string? Password { get; set; }
    }
}
