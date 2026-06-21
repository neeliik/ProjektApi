using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjektApi.Data;
using ProjektApi.DTO;
using ProjektApi.Models;

namespace ProjektApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ZadaniaController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ZadaniaController(ApplicationDbContext context)
    {
        _context = context;
    }

    private string UserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = UserId();

        var zadania = await _context.Zadania
            .Include(z => z.Projekt)
            .Where(z => z.UserId == userId || z.Projekt!.OwnerId == userId)
            .Select(z => new
            {
                z.Id,
                z.Nazwa,
                z.Wykonane,
                z.ProjektId,
                ProjektNazwa = z.Projekt!.Nazwa,
                z.UserId
            })
            .ToListAsync();

        return Ok(zadania);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var userId = UserId();

        var zadanie = await _context.Zadania
            .Include(z => z.Projekt)
            .Where(z =>
                z.Id == id &&
                (z.UserId == userId || z.Projekt!.OwnerId == userId))
            .Select(z => new
            {
                z.Id,
                z.Nazwa,
                z.Wykonane,
                z.ProjektId,
                ProjektNazwa = z.Projekt!.Nazwa,
                z.UserId
            })
            .FirstOrDefaultAsync();

        if (zadanie == null)
            return NotFound();

        return Ok(zadanie);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ZadanieCreateDto dto)
    {
        var userId = UserId();

        var projekt = await _context.Projekty
            .FirstOrDefaultAsync(x => x.Id == dto.ProjektId && x.OwnerId == userId);

        if (projekt == null)
            return BadRequest("Projekt nie istnieje lub nie jesteś właścicielem.");

        var zadanie = new Zadanie
        {
            Nazwa = dto.Nazwa,
            ProjektId = dto.ProjektId,
            UserId = dto.UserId,
            Wykonane = false
        };

        _context.Zadania.Add(zadanie);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            zadanie.Id,
            zadanie.Nazwa,
            zadanie.Wykonane,
            zadanie.ProjektId,
            zadanie.UserId
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ZadanieUpdateDto dto)
    {
        var userId = UserId();

        var zadanie = await _context.Zadania
            .Include(z => z.Projekt)
            .FirstOrDefaultAsync(z => z.Id == id && z.Projekt!.OwnerId == userId);

        if (zadanie == null)
            return NotFound();

        zadanie.Nazwa = dto.Nazwa;
        zadanie.Wykonane = dto.Wykonane;
        zadanie.UserId = dto.UserId;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = UserId();

        var zadanie = await _context.Zadania
            .Include(z => z.Projekt)
            .FirstOrDefaultAsync(z => z.Id == id && z.Projekt!.OwnerId == userId);

        if (zadanie == null)
            return NotFound();

        _context.Zadania.Remove(zadanie);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}