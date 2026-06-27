using AIS.WebApi.Data;
using AIS.WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AIS.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeacherController : ControllerBase
{
    private readonly AppDbContext _db;

    public TeacherController(AppDbContext db) => _db = db;

    [HttpGet("loads")]
    public async Task<IActionResult> GetLoads([FromQuery] int employeeId)
    {
        var loads = await _db.AcademicLoads
            .Where(l => l.EmployeeID == employeeId)
            .Include(l => l.Discipline)
            .Include(l => l.Group)
            .Select(l => new
            {
                l.LoadID,
                l.DisciplineID,
                DisciplineName = l.Discipline!.DisciplineName,
                l.GroupID,
                GroupName = l.Group!.GroupName
            })
            .ToListAsync();

        return Ok(loads);
    }

    [HttpGet("schedule")]
    public async Task<IActionResult> GetSchedule([FromQuery] int employeeId)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var weekStart = today.AddDays(-(int)today.DayOfWeek + (today.DayOfWeek == DayOfWeek.Sunday ? -6 : 1));
        var weekEnd = weekStart.AddDays(6);

        var items = await _db.Schedules
            .Where(s => s.Load!.EmployeeID == employeeId
                        && s.ClassDate >= weekStart
                        && s.ClassDate <= weekEnd)
            .Include(s => s.Load)!.ThenInclude(l => l!.Discipline)
            .Include(s => s.Load)!.ThenInclude(l => l!.Group)
            .OrderBy(s => s.ClassDate).ThenBy(s => s.ClassNumber)
            .Select(s => new
            {
                s.ScheduleID,
                s.ClassDate,
                s.ClassNumber,
                s.RoomNumber,
                DisciplineName = s.Load!.Discipline!.DisciplineName,
                GroupName = s.Load.Group!.GroupName,
                s.LoadID
            })
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("students")]
    public async Task<IActionResult> GetStudents([FromQuery] int loadId)
    {
        var load = await _db.AcademicLoads
            .Include(l => l.Group)
            .FirstOrDefaultAsync(l => l.LoadID == loadId);

        if (load == null) return NotFound();

        var students = await _db.Students
            .Where(s => s.GroupID == load.GroupID)
            .OrderBy(s => s.LastName)
            .Select(s => new
            {
                s.StudentID,
                s.LastName,
                s.FirstName,
                s.MiddleName
            })
            .ToListAsync();

        return Ok(students);
    }

    [HttpGet("journal")]
    public async Task<IActionResult> GetJournal([FromQuery] int loadId, [FromQuery] int? scheduleId)
    {
        var load = await _db.AcademicLoads.FindAsync(loadId);
        if (load == null) return NotFound();

        var scheduleQuery = _db.Schedules.Where(s => s.LoadID == loadId);
        if (scheduleId.HasValue)
            scheduleQuery = scheduleQuery.Where(s => s.ScheduleID == scheduleId);

        var scheduleIds = await scheduleQuery.Select(s => s.ScheduleID).ToListAsync();

        var entries = await _db.Journal
            .Where(j => scheduleIds.Contains(j.ScheduleID))
            .Include(j => j.Student)
            .Select(j => new
            {
                j.JournalID,
                j.StudentID,
                StudentName = $"{j.Student!.LastName} {j.Student.FirstName} {j.Student.MiddleName}".Trim(),
                j.ScheduleID,
                j.Grade,
                j.Comment
            })
            .ToListAsync();

        var schedules = await _db.Schedules
            .Where(s => s.LoadID == loadId)
            .OrderByDescending(s => s.ClassDate)
            .Select(s => new { s.ScheduleID, s.ClassDate, s.ClassNumber })
            .ToListAsync();

        return Ok(new { schedules, entries });
    }

    [HttpPost("journal")]
    public async Task<IActionResult> UpsertJournal([FromBody] JournalUpsertDto dto)
    {
        var existing = await _db.Journal
            .FirstOrDefaultAsync(j => j.StudentID == dto.StudentID && j.ScheduleID == dto.ScheduleID);

        if (existing != null)
        {
            existing.Grade = dto.Grade;
            existing.Comment = dto.Comment;
        }
        else
        {
            _db.Journal.Add(new JournalEntry
            {
                StudentID = dto.StudentID,
                ScheduleID = dto.ScheduleID,
                Grade = dto.Grade,
                Comment = dto.Comment
            });
        }

        await _db.SaveChangesAsync();
        return Ok(new { message = "Сохранено" });
    }

    [HttpDelete("journal/{id:int}")]
    public async Task<IActionResult> DeleteJournal(int id)
    {
        var entry = await _db.Journal.FindAsync(id);
        if (entry == null) return NotFound();
        _db.Journal.Remove(entry);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Удалено" });
    }
}

public class JournalUpsertDto
{
    public int StudentID { get; set; }
    public int ScheduleID { get; set; }
    public string? Grade { get; set; }
    public string? Comment { get; set; }
}
