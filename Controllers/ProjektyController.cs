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
public class ProjektyController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ProjektyController(ApplicationDbContext context)
    {
        _context = context;
    }

    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetUserId();

        var projekty = await _context.Projekty
            .Include(p => p.Zadania)
            .Where(p =>
                p.OwnerId == userId ||
                p.Zadania.Any(z => z.UserId == userId))
            .Select(p => new
            {
                p.Id,
                p.Nazwa,
                p.Opis,
                p.OwnerId,
                LiczbaZadan = p.Zadania.Count
            })
            .ToListAsync();

        return Ok(projekty);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = GetUserId();

        var projekt = await _context.Projekty
            .Include(p => p.Zadania)
            .FirstOrDefaultAsync(p =>
                p.Id == id &&
                (p.OwnerId == userId || p.Zadania.Any(z => z.UserId == userId)));

        if (projekt == null)
        {
            return NotFound();
        }

        return Ok(new
        {
            projekt.Id,
            projekt.Nazwa,
            projekt.Opis,
            projekt.OwnerId,
            Zadania = projekt.Zadania.Select(z => new
            {
                z.Id,
                z.Nazwa,
                z.Wykonane,
                z.UserId
            })
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProjektCreateDto dto)
    {
        var userId = GetUserId();

        var projekt = new Projekt
        {
            Nazwa = dto.Nazwa,
            Opis = dto.Opis,
            OwnerId = userId
        };

        _context.Projekty.Add(projekt);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = projekt.Id }, new
        {
            projekt.Id,
            projekt.Nazwa,
            projekt.Opis,
            projekt.OwnerId
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ProjektUpdateDto dto)
    {
        var userId = GetUserId();

        var projekt = await _context.Projekty
            .FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == userId);

        if (projekt == null)
        {
            return NotFound();
        }

        projekt.Nazwa = dto.Nazwa;
        projekt.Opis = dto.Opis;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();

        var projekt = await _context.Projekty
            .Include(p => p.Zadania)
            .FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == userId);

        if (projekt == null)
        {
            return NotFound();
        }

        _context.Zadania.RemoveRange(projekt.Zadania);
        _context.Projekty.Remove(projekt);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}