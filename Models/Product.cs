using System; // ใช้สำหรับ DateTime
using System.ComponentModel.DataAnnotations; // ใช้สำหรับ Data Annotations Validation

namespace Dot_Net.Models
{
    // คลาส Product เป็นโมเดลสำหรับเก็บข้อมูลสินค้า
    // คลาสนี้จะถูกแมปเป็นตาราง Products ในฐานข้อมูล
    public class Product
    {
        // Id: Primary Key ของสินค้า (Auto increment)
        public int Id { get; set; }

        // Name: ชื่อสินค้า (Required - ต้องระบุเสมอ)
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        // Price: ราคาสินค้า (ต้องอยู่ในช่วง 0.01 ถึง 99999)
        [Range(0.01, 99999, ErrorMessage = "Price must be between 0.01 and 99999")]
        public decimal Price { get; set; }

        // CreatedAt: วันที่และเวลาที่สร้างข้อมูล (ค่าเริ่มต้นคือเวลาปัจจุบัน UTC)
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}