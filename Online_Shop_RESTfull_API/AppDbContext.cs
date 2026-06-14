
using Microsoft.EntityFrameworkCore;
using Online_Shop_RESTfull_API.Model;

namespace Online_Shop_RESTfull_API
{
    public class AppDbContext : DbContext
    {
        // Передаємо налаштування (наприклад, рядок підключення) з Program.cs
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Вказуємо, які таблиці ми хочемо бачити в базі даних
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<User> User { get; set; }

    }
}
