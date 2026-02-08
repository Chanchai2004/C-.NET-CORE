// Import namespace สำหรับ Entity Framework Core
using Microsoft.EntityFrameworkCore;

// สร้าง WebApplication builder สำหรับตั้งค่าแอปพลิเคชัน
var builder = WebApplication.CreateBuilder(args);

// ลงทะเบียน AppDbContext ใน Dependency Injection Container
// AddDbContext: เพิ่ม DbContext สำหรับเชื่อมต่อฐานข้อมูล
// UseNpgsql: กำหนดให้ใช้ PostgreSQL เป็น database provider
// GetConnectionString: ดึง connection string จาก appsettings.json ชื่อ "DefaultConnection"
builder.Services.AddDbContext<Dot_Net.Data.AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// ลงทะเบียน ProductRepository ใน Dependency Injection Container
// AddScoped: สร้าง instance ใหม่สำหรับแต่ละ HTTP request
// เชื่อม IProductRepository (interface) กับ ProductRepository (implementation)
builder.Services.AddScoped<Dot_Net.Repositories.IProductRepository, Dot_Net.Repositories.ProductRepository>();

// เพิ่ม Controllers service เพื่อให้ ASP.NET Core รู้จัก API Controllers
builder.Services.AddControllers();

// เพิ่ม OpenAPI/Swagger สำหรับ documentation (optional)
builder.Services.AddOpenApi();

// Build แอปพลิเคชันจาก builder
var app = builder.Build();

// เพิ่ม Custom Middleware สำหรับ log HTTP request และ response
// Middleware นี้จะทำงานก่อนส่งต่อไปยัง controller
app.Use(async (context, next) =>
{
    // เก็บข้อมูล HTTP Method (GET, POST, PUT, DELETE)
    var method = context.Request.Method;
    // เก็บ path ของ request (เช่น /api/Products)
    var path = context.Request.Path;
    
    // ดำเนินการ request ต่อไปยัง middleware/controller ถัดไป
    await next();
    
    // หลังจาก request เสร็จ เก็บ HTTP status code
    var statusCode = context.Response.StatusCode;
    // พิมพ์ log ออกมาแบบบรรทัดเดียว: [เวลา] METHOD PATH => Status: CODE
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {method} {path} => Status: {statusCode}");
});

// ตั้งค่า HTTP request pipeline
// ตรวจสอบว่าอยู่ใน Development environment หรือไม่
if (app.Environment.IsDevelopment())
{
    // เปิดใช้งาน OpenAPI/Swagger ใน Development mode
    app.MapOpenApi();
}

// เปิดใช้งาน HTTPS Redirection (redirect HTTP ไป HTTPS อัตโนมัติ)
app.UseHttpsRedirection();

// Map controllers: เชื่อม route ทั้งหมดจาก Controllers กับ HTTP endpoints
app.MapControllers();

// เริ่มรันแอปพลิเคชัน และรอรับ HTTP requests
app.Run();
