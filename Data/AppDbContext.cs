using Microsoft.EntityFrameworkCore; // ใช้สำหรับ EF Core
using Dot_Net.Models; // อ้างอิงโมเดล Product

namespace Dot_Net.Data
{
    // คลาส AppDbContext เป็นตัวกลางระหว่างโมเดลกับฐานข้อมูล PostgreSQL
    // สืบทอดจาก DbContext ของ EF Core
    public class AppDbContext : DbContext
    {
        // Constructor รับ DbContextOptions เพื่อกำหนด connection string และ provider (PostgreSQL)
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // DbSet<Product> แทนตาราง Products ในฐานข้อมูล
        // ใช้สำหรับ query, insert, update, delete ข้อมูล Product
        public DbSet<Product> Products { get; set; }
    }
}