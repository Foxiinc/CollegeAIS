using AIS.WebApi.Data;
using AIS.WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace AIS.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public EmployeesController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] string? sortBy,
        [FromQuery] int? statusId)
    {
        var query = _db.Employees
            .Include(e => e.Status)
            .Include(e => e.Specialty)
            .Include(e => e.Role)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.ToLower();
            query = query.Where(e =>
                e.LastName.ToLower().Contains(s) ||
                e.FirstName.ToLower().Contains(s) ||
                (e.MiddleName != null && e.MiddleName.ToLower().Contains(s)));
        }

        if (statusId.HasValue)
            query = query.Where(e => e.StatusID == statusId);

        query = sortBy == "name"
            ? query.OrderBy(e => e.LastName).ThenBy(e => e.FirstName)
            : query.OrderBy(e => e.EmployeeID);

        var result = await query.Select(e => new
        {
            e.EmployeeID,
            e.LastName,
            e.FirstName,
            e.MiddleName,
            e.Email,
            e.StatusID,
            StatusName = e.Status != null ? e.Status.StatusName : null,
            e.SpecialtyID,
            SpecialtyName = e.Specialty != null ? e.Specialty.SpecialtyName : null,
            e.Login,
            e.RoleID,
            RoleName = e.Role != null ? e.Role.RoleName : null,
            e.PhotoPath
        }).ToListAsync();

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var emp = await _db.Employees
            .Include(e => e.Status)
            .Include(e => e.Specialty)
            .Include(e => e.Role)
            .FirstOrDefaultAsync(e => e.EmployeeID == id);

        if (emp == null) return NotFound();
        return Ok(emp);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] EmployeeFormDto dto, IFormFile? photo)
    {
        var employee = new Employee
        {
            LastName = dto.LastName,
            FirstName = dto.FirstName,
            MiddleName = dto.MiddleName,
            Email = dto.Email,
            StatusID = dto.StatusID,
            SpecialtyID = dto.SpecialtyID,
            Login = dto.Login,
            Password = dto.Password,
            RoleID = dto.RoleID
        };

        if (photo != null)
            employee.PhotoPath = await SavePhotoAsync(photo, 0);

        _db.Employees.Add(employee);
        await _db.SaveChangesAsync();

        if (photo != null && employee.PhotoPath != null)
        {
            var newPath = await RenamePhotoAsync(employee.PhotoPath, employee.EmployeeID);
            employee.PhotoPath = newPath;
            await _db.SaveChangesAsync();
        }

        return Ok(employee);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromForm] EmployeeFormDto dto, IFormFile? photo)
    {
        var emp = await _db.Employees.FindAsync(id);
        if (emp == null) return NotFound();

        emp.LastName = dto.LastName;
        emp.FirstName = dto.FirstName;
        emp.MiddleName = dto.MiddleName;
        emp.Email = dto.Email;
        emp.StatusID = dto.StatusID;
        emp.SpecialtyID = dto.SpecialtyID;
        emp.Login = dto.Login;
        if (!string.IsNullOrWhiteSpace(dto.Password))
            emp.Password = dto.Password;
        emp.RoleID = dto.RoleID;

        if (photo != null)
        {
            if (!string.IsNullOrEmpty(emp.PhotoPath))
                DeletePhotoFile(emp.PhotoPath);
            emp.PhotoPath = await SavePhotoAsync(photo, id);
        }

        await _db.SaveChangesAsync();
        return Ok(emp);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var emp = await _db.Employees.FindAsync(id);
        if (emp == null) return NotFound();

        if (!string.IsNullOrEmpty(emp.PhotoPath))
            DeletePhotoFile(emp.PhotoPath);

        _db.Employees.Remove(emp);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Удалено успешно" });
    }

    [HttpGet("export")]
    public async Task<IActionResult> ExportToExcel()
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        var employees = await _db.Employees
            .Include(e => e.Status)
            .Include(e => e.Role)
            .OrderBy(e => e.LastName)
            .ToListAsync();

        using var package = new ExcelPackage();
        var ws = package.Workbook.Worksheets.Add("Сотрудники");
        ws.Cells[1, 1].Value = "ID";
        ws.Cells[1, 2].Value = "Фамилия";
        ws.Cells[1, 3].Value = "Имя";
        ws.Cells[1, 4].Value = "Отчество";
        ws.Cells[1, 5].Value = "Email";
        ws.Cells[1, 6].Value = "Статус";
        ws.Cells[1, 7].Value = "Роль";

        for (int i = 0; i < employees.Count; i++)
        {
            var e = employees[i];
            ws.Cells[i + 2, 1].Value = e.EmployeeID;
            ws.Cells[i + 2, 2].Value = e.LastName;
            ws.Cells[i + 2, 3].Value = e.FirstName;
            ws.Cells[i + 2, 4].Value = e.MiddleName;
            ws.Cells[i + 2, 5].Value = e.Email;
            ws.Cells[i + 2, 6].Value = e.Status?.StatusName;
            ws.Cells[i + 2, 7].Value = e.Role?.RoleName;
        }

        var stream = new MemoryStream();
        package.SaveAs(stream);
        stream.Position = 0;
        return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Employees.xlsx");
    }

    private async Task<string> SavePhotoAsync(IFormFile photo, int employeeId)
    {
        var dir = Path.Combine(_env.WebRootPath, "uploads", "photos");
        Directory.CreateDirectory(dir);
        var ext = Path.GetExtension(photo.FileName);
        var fileName = employeeId > 0
            ? $"{employeeId}_{Guid.NewGuid():N}{ext}"
            : $"temp_{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(dir, fileName);
        await using var stream = new FileStream(fullPath, FileMode.Create);
        await photo.CopyToAsync(stream);
        return $"/uploads/photos/{fileName}";
    }

    private async Task<string> RenamePhotoAsync(string photoPath, int employeeId)
    {
        var fileName = Path.GetFileName(photoPath);
        var dir = Path.Combine(_env.WebRootPath, "uploads", "photos");
        var oldFull = Path.Combine(dir, fileName);
        if (!System.IO.File.Exists(oldFull)) return photoPath;

        var ext = Path.GetExtension(fileName);
        var newName = $"{employeeId}_{Guid.NewGuid():N}{ext}";
        var newFull = Path.Combine(dir, newName);
        System.IO.File.Move(oldFull, newFull);
        await Task.CompletedTask;
        return $"/uploads/photos/{newName}";
    }

    private void DeletePhotoFile(string photoPath)
    {
        var full = Path.Combine(_env.WebRootPath, photoPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (System.IO.File.Exists(full))
            System.IO.File.Delete(full);
    }
}

public class EmployeeFormDto
{
    public string LastName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string? MiddleName { get; set; }
    public string Email { get; set; } = "";
    public int? StatusID { get; set; }
    public int? SpecialtyID { get; set; }
    public string Login { get; set; } = "";
    public string Password { get; set; } = "";
    public int? RoleID { get; set; }
}
