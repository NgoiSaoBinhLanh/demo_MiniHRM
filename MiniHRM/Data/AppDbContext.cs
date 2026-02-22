using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MiniHRM.Models;
namespace MiniHRM.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Employee> Employees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Tạo file database có tên hrm_database.db nằm trong thư mục chạy app
            optionsBuilder.UseSqlite("Data Source=hrm_database.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Tạo dữ liệu mẫu (Seed Data)
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "admin", Password = "123", Role = "Admin" },
                new User { Id = 2, Username = "staff", Password = "123", Role = "Staff" }
            );

            modelBuilder.Entity<Employee>().HasData(
                new Employee { Id = 1, FullName = "Nguyễn Văn A", Department = "IT", Email = "a@gmail.com", Phone = "0123", Status = "Đang làm việc" },
                new Employee { Id = 2, FullName = "Trần Thị B", Department = "HR", Email = "b@gmail.com", Phone = "0456", Status = "Đang làm việc" }
            );
        }
    }
}
