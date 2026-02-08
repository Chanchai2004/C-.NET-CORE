using System.Collections.Generic; // ใช้สำหรับ List และ IEnumerable
using System.Threading.Tasks; // ใช้สำหรับ async/await
using Microsoft.EntityFrameworkCore; // ใช้สำหรับ EF Core
using Dot_Net.Models; // อ้างอิงโมเดล Product
using Dot_Net.Data; // อ้างอิง AppDbContext

namespace Dot_Net.Repositories
{
    // คลาสนี้ implement IProductRepository สำหรับจัดการข้อมูลสินค้า
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context; // ตัวแปรสำหรับเชื่อมต่อฐานข้อมูล
        public ProductRepository(AppDbContext context) => _context = context; // Constructor inject DbContext

        // ดึงสินค้าทั้งหมดแบบ async
        public async Task<IEnumerable<Product>> GetAllAsync() =>
            await _context.Products.AsNoTracking().ToListAsync();

        // ดึงสินค้าตาม Id แบบ async
        public async Task<Product> GetByIdAsync(int id) =>
            await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

        // เพิ่มสินค้าใหม่แบบ async
        public async Task<Product> AddAsync(Product product)
        {
            _context.Products.Add(product); // เพิ่มสินค้าเข้า DbSet
            await _context.SaveChangesAsync(); // บันทึกลงฐานข้อมูล
            return product; // คืนค่าข้อมูลที่เพิ่ม
        }

        // อัปเดตสินค้าแบบ async
        public async Task<bool> UpdateAsync(Product product)
        {
            var exists = await _context.Products.AnyAsync(p => p.Id == product.Id); // ตรวจสอบว่ามีสินค้านี้ไหม
            if (!exists) return false; // ถ้าไม่มี คืน false
            _context.Products.Update(product); // อัปเดตข้อมูลสินค้า
            await _context.SaveChangesAsync(); // บันทึกลงฐานข้อมูล
            return true; // คืน true ถ้าอัปเดตสำเร็จ
        }

        // ลบสินค้าแบบ async
        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id); // ค้นหาสินค้าตาม Id
            if (product == null) return false; // ถ้าไม่เจอ คืน false
            _context.Products.Remove(product); // ลบสินค้าออกจาก DbSet
            await _context.SaveChangesAsync(); // บันทึกลงฐานข้อมูล
            return true; // คืน true ถ้าลบสำเร็จ
        }
    }
}