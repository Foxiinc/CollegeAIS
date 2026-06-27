using AIS.WebApi.Data;
using AIS.WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AIS.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentHeadController : ControllerBase
{
    private readonly AppDbContext _db;

    public DepartmentHeadController(AppDbContext db) => _db = db;

    [HttpGet("groups")]
    public async Task<IActionResult> GetGroups([FromQuery] int headId)
    {
        var groups = await _db.StudentGroups
            .Where(g => g.DepartmentHeadID == headId)
            .Include(g => g.Specialty)
            .Select(g => new
            {
                g.GroupID,
                g.GroupName,
                g.SpecialtyID,
                SpecialtyName = g.Specialty != null ? g.Specialty.SpecialtyName : null,
                StudentCount = _db.Students.Count(s => s.GroupID == g.GroupID)
            })
            .ToListAsync();

        return Ok(groups);
    }

    [HttpPost("groups")]
    public async Task<IActionResult> CreateGroup([FromBody] GroupDto dto)
    {
        var group = new StudentGroup
        {
            GroupName = dto.GroupName,
            SpecialtyID = dto.SpecialtyID,
            DepartmentHeadID = dto.DepartmentHeadID
        };
        _db.StudentGroups.Add(group);
        await _db.SaveChangesAsync();
        return Ok(group);
    }

    [HttpDelete("groups/{id:int}")]
    public async Task<IActionResult> DeleteGroup(int id)
    {
        var group = await _db.StudentGroups.FindAsync(id);
        if (group == null) return NotFound();
        _db.StudentGroups.Remove(group);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Группа удалена" });
    }

    [HttpGet("loads")]
    public async Task<IActionResult> GetLoads([FromQuery] int headId)
    {
        var groupIds = await _db.StudentGroups
            .Where(g => g.DepartmentHeadID == headId)
            .Select(g => g.GroupID)
            .ToListAsync();

        var loads = await _db.AcademicLoads
            .Where(l => groupIds.Contains(l.GroupID))
            .Include(l => l.Employee)
            .Include(l => l.Discipline)
            .Include(l => l.Group)
            .Select(l => new
            {
                l.LoadID,
                l.EmployeeID,
                TeacherName = $"{l.Employee!.LastName} {l.Employee.FirstName}",
                l.DisciplineID,
                DisciplineName = l.Discipline!.DisciplineName,
                l.GroupID,
                GroupName = l.Group!.GroupName
            })
            .ToListAsync();

        return Ok(loads);
    }

    [HttpPost("loads")]
    public async Task<IActionResult> AssignLoad([FromBody] LoadAssignDto dto)
    {
        var exists = await _db.AcademicLoads.AnyAsync(l =>
            l.EmployeeID == dto.EmployeeID &&
            l.DisciplineID == dto.DisciplineID &&
            l.GroupID == dto.GroupID);

        if (exists)
            return BadRequest(new { message = "Такая нагрузка уже назначена" });

        var load = new AcademicLoad
        {
            EmployeeID = dto.EmployeeID,
            DisciplineID = dto.DisciplineID,
            GroupID = dto.GroupID
        };
        _db.AcademicLoads.Add(load);
        await _db.SaveChangesAsync();
        return Ok(load);
    }

    [HttpDelete("loads/{id:int}")]
    public async Task<IActionResult> DeleteLoad(int id)
    {
        var load = await _db.AcademicLoads.FindAsync(id);
        if (load == null) return NotFound();
        _db.AcademicLoads.Remove(load);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Нагрузка снята" });
    }

    [HttpGet("teachers")]
    public async Task<IActionResult> GetTeachers()
    {
        var teachers = await _db.Employees
            .Include(e => e.Role)
            .Where(e => e.Role!.RoleName == "Teacher")
            .Select(e => new
            {
                e.EmployeeID,
                Name = $"{e.LastName} {e.FirstName} {e.MiddleName}".Trim()
            })
            .ToListAsync();
        return Ok(teachers);
    }

    [HttpGet("disciplines")]
    public async Task<IActionResult> GetDisciplines()
    {
        var items = await _db.Disciplines
            .Select(d => new { d.DisciplineID, d.DisciplineName, d.SpecialtyID })
            .ToListAsync();
        return Ok(items);
    }

    [HttpGet("analytics")]
    public async Task<IActionResult> GetAnalytics([FromQuery] int headId)
    {
        var groupIds = await _db.StudentGroups
            .Where(g => g.DepartmentHeadID == headId)
            .Select(g => g.GroupID)
            .ToListAsync();

        var studentIds = await _db.Students
            .Where(s => groupIds.Contains(s.GroupID ?? 0))
            .Select(s => s.StudentID)
            .ToListAsync();

        var grades = await _db.Journal
            .Where(j => studentIds.Contains(j.StudentID) && j.Grade != null && j.Grade != "Н")
            .Select(j => j.Grade)
            .ToListAsync();

        var numeric = grades
            .Select(g => int.TryParse(g, out var n) ? (int?)n : null)
            .Where(n => n.HasValue)
            .Select(n => n!.Value)
            .ToList();

        var avg = numeric.Count > 0 ? Math.Round(numeric.Average(), 2) : 0;

        var byGroup = await _db.StudentGroups
            .Where(g => groupIds.Contains(g.GroupID))
            .Select(g => new
            {
                g.GroupName,
                StudentCount = _db.Students.Count(s => s.GroupID == g.GroupID),
                AvgGrade = _db.Journal
                    .Where(j => _db.Students.Any(s => s.GroupID == g.GroupID && s.StudentID == j.StudentID)
                                && j.Grade != null && j.Grade != "Н")
                    .Select(j => j.Grade)
                    .ToList()
            })
            .ToListAsync();

        var groupStats = byGroup.Select(g =>
        {
            var nums = g.AvgGrade
                .Select(x => int.TryParse(x, out var n) ? (int?)n : null)
                .Where(n => n.HasValue)
                .Select(n => n!.Value)
                .ToList();
            return new
            {
                g.GroupName,
                g.StudentCount,
                AverageGrade = nums.Count > 0 ? Math.Round(nums.Average(), 2) : (double?)null
            };
        });

        return Ok(new
        {
            totalGroups = groupIds.Count,
            totalStudents = studentIds.Count,
            overallAverage = avg,
            groups = groupStats
        });
    }
}

public class GroupDto
{
    public string GroupName { get; set; } = "";
    public int? SpecialtyID { get; set; }
    public int DepartmentHeadID { get; set; }
}

public class LoadAssignDto
{
    public int EmployeeID { get; set; }
    public int DisciplineID { get; set; }
    public int GroupID { get; set; }
}
