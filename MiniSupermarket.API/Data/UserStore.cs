using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    // Kho dữ liệu người dùng In-Memory dùng chung cho AuthController và UsersController
    public static class UserStore
    {
        public static readonly List<User> Users = new()
        {
            new User
            {
                UserId = 1,
                Username = "admin",
                Password = "123456",
                FullName = "Quản trị viên hệ thống",
                Role = "Admin",
                IsActive = true
            },
            new User
            {
                UserId = 2,
                Username = "cashier",
                Password = "123456",
                FullName = "Nhân viên Thu ngân 1",
                Role = "Cashier",
                IsActive = true
            },
            new User
            {
                UserId = 3,
                Username = "cashier2",
                Password = "123456",
                FullName = "Nhân viên Thu ngân 2",
                Role = "Cashier",
                IsActive = true
            }
        };
    }
}
