using System.Collections.Generic; // ใช้สำหรับ IEnumerable
using System.Threading.Tasks; // ใช้สำหรับ async/await
using Dot_Net.Models; // อ้างอิงโมเดล Product

namespace Dot_Net.Repositories
{
    // Interface IProductRepository กำหนด contract (สัญญา) สำหรับการจัดการข้อมูล Product
    // ใช้ Repository Pattern เพื่อแยก business logic ออกจาก data access
    public interface IProductRepository
    {
        // GetAllAsync: ดึงข้อมูลสินค้าทั้งหมดแบบ asynchronous
        // คืนค่า: IEnumerable<Product> (รายการสินค้าทั้งหมด)
        Task<IEnumerable<Product>> GetAllAsync();
        
        // GetByIdAsync: ดึงข้อมูลสินค้าตาม Id แบบ asynchronous
        // พารามิเตอร์: id (รหัสสินค้า)
        // คืนค่า: Product (ข้อมูลสินค้า) หรือ null ถ้าไม่พบ
        Task<Product> GetByIdAsync(int id);
        
        // AddAsync: เพิ่มสินค้าใหม่แบบ asynchronous
        // พารามิเตอร์: product (ข้อมูลสินค้าที่ต้องการเพิ่ม)
        // คืนค่า: Product (ข้อมูลสินค้าที่เพิ่มแล้ว พร้อม Id)
        Task<Product> AddAsync(Product product);
        
        // UpdateAsync: แก้ไขข้อมูลสินค้าแบบ asynchronous
        // พารามิเตอร์: product (ข้อมูลสินค้าที่ต้องการแก้ไข)
        // คืนค่า: bool (true ถ้าสำเร็จ, false ถ้าไม่พบสินค้านั้น)
        Task<bool> UpdateAsync(Product product);
        
        // DeleteAsync: ลบสินค้าแบบ asynchronous
        // พารามิเตอร์: id (รหัสสินค้าที่ต้องการลบ)
        // คืนค่า: bool (true ถ้าสำเร็จ, false ถ้าไม่พบสินค้านั้น)
        Task<bool> DeleteAsync(int id);
    }
}
