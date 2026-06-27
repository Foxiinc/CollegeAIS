using AIS.WebApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AIS.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LookupsController : ControllerBase
{
    private readonly AppDbContext _db;

    public LookupsController(AppDbContext db) => _db = db;

    [HttpGet("statuses")]
    public async Task<IActionResult> Statuses() =>
        Ok(await _db.Statuses.OrderBy(s => s.StatusID).ToListAsync());

    [HttpGet("specialties")]
    public async Task<IActionResult> Specialties() =>
        Ok(await _db.Specialties.OrderBy(s => s.SpecialtyID).ToListAsync());

    [HttpGet("roles")]
    public async Task<IActionResult> Roles() =>
        Ok(await _db.Roles.OrderBy(r => r.RoleID).ToListAsync());
}
