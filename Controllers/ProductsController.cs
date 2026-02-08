using Microsoft.AspNetCore.Mvc; // ใช้สำหรับ Controllers และ Action Results
using System.Collections.Generic; // ใช้สำหรับ IEnumerable
using System.Threading.Tasks; // ใช้สำหรับ async/await
using Dot_Net.Models; // อ้างอิงโมเดล Product
using Dot_Net.Repositories; // อ้างอิง IProductRepository

namespace Dot_Net.Controllers
{
    // ApiController attribute: บอกว่าคลาสนี้เป็น API Controller
    [ApiController]
    // Route: กำหนด base path เป็น /api/Products (controller name จะแทนที่ [controller])
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        // ตัวแปรสำหรับเก็บ repository (Dependency Injection)
        private readonly IProductRepository _repository;
        
        // Constructor: รับ IProductRepository ผ่าน Dependency Injection
        public ProductsController(IProductRepository repository) => _repository = repository;

        // GET: /api/Products - ดึงข้อมูลสินค้าทั้งหมด
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> Get()
        {
            // เรียก repository เพื่อดึงข้อมูลสินค้าทั้งหมด
            var products = await _repository.GetAllAsync();
            // คืนค่า HTTP 200 OK พร้อมข้อมูลสินค้า
            return Ok(products);
        }

        // GET: /api/Products/{id} - ดึงข้อมูลสินค้าตาม Id
        [HttpGet(\"{id}\")]
        public async Task<ActionResult<Product>> Get(int id)
        {
            // เรียก repository เพื่อดึงข้อมูลสินค้าตาม Id
            var product = await _repository.GetByIdAsync(id);
            // ถ้าไม่พบสินค้า คืน HTTP 404 Not Found
            if (product == null) return NotFound();
            // ถ้าพบ คืน HTTP 200 OK พร้อมข้อมูลสินค้า
            return Ok(product);
        }

        // POST: /api/Products - เพิ่มสินค้าใหม่
        [HttpPost]
        public async Task<ActionResult<Product>> Post(Product product)
        {
            // ตรวจสอบ validation (Data Annotations)
            if (!ModelState.IsValid) return BadRequest(ModelState);
            // เรียก repository เพื่อเพิ่มสินค้าใหม่
            var created = await _repository.AddAsync(product);
            // คืน HTTP 201 Created พร้อม location header และข้อมูลสินค้าที่สร้าง
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        // PUT: /api/Products/{id} - แก้ไขข้อมูลสินค้า
        [HttpPut(\"{id}\")]
        public async Task<IActionResult> Put(int id, Product product)
        {
            // ตรวจสอบว่า Id ใน URL ตรงกับ Id ใน body หรือไม่
            if (id != product.Id) return BadRequest();
            // ตรวจสอบ validation
            if (!ModelState.IsValid) return BadRequest(ModelState);
            // เรียก repository เพื่ออัปเดตสินค้า
            var updated = await _repository.UpdateAsync(product);
            // ถ้าไม่พบสินค้า คืน HTTP 404 Not Found
            if (!updated) return NotFound();
            // ถ้าสำเร็จ คืน HTTP 204 No Content
            return NoContent();
        }

        // DELETE: /api/Products/{id} - ลบสินค้า
        [HttpDelete(\"{id}\")]
        public async Task<IActionResult> Delete(int id)
        {
            // เรียก repository เพื่อลบสินค้า
            var deleted = await _repository.DeleteAsync(id);
            // ถ้าไม่พบสินค้า คืน HTTP 404 Not Found
            if (!deleted) return NotFound();
            // ถ้าสำเร็จ คืน HTTP 204 No Content
            return NoContent();
        }
    }
}
