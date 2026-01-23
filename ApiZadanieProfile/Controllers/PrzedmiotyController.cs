using ApiZadanieProfile.Data;
using ApiZadanieProfile.DTOs;
using ApiZadanieProfile.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ApiZadanieProfile.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PrzedmiotyController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PrzedmiotyController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        // GET: api/przedmioty
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EntityDto>>> GetPrzedmioty()
        {
            var userId = GetCurrentUserId();

            var przedmioty = await _context.Przedmioty
                .Where(p => p.UserId == userId)
                .Select(p => new EntityDto
                {
                    Id = p.Id,
                    Nazwa = p.Nazwa,
                    Opis = p.Opis,
                    Tags = _context.TagAssignments
                        .Where(ta => ta.EntityType == "Przedmiot" && ta.EntityId == p.Id && ta.UserId == userId)
                        .Select(ta => new TagDto
                        {
                            Id = ta.Tag!.Id,
                            Name = ta.Tag.Name,
                            Color = ta.Tag.Color
                        })
                        .ToList()
                })
                .ToListAsync();

            return Ok(przedmioty);
        }

        // GET: api/przedmioty/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EntityDto>> GetPrzedmiot(int id)
        {
            var userId = GetCurrentUserId();

            var przedmiot = await _context.Przedmioty
                .Where(p => p.Id == id && p.UserId == userId)
                .Select(p => new EntityDto
                {
                    Id = p.Id,
                    Nazwa = p.Nazwa,
                    Opis = p.Opis,
                    Tags = _context.TagAssignments
                        .Where(ta => ta.EntityType == "Przedmiot" && ta.EntityId == p.Id && ta.UserId == userId)
                        .Select(ta => new TagDto
                        {
                            Id = ta.Tag!.Id,
                            Name = ta.Tag.Name,
                            Color = ta.Tag.Color
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (przedmiot == null)
                return NotFound();

            return Ok(przedmiot);
        }

        // GET: api/przedmioty/by-tag/5
        [HttpGet("by-tag/{tagId}")]
        public async Task<ActionResult<IEnumerable<EntityDto>>> GetPrzedmiotyByTag(int tagId)
        {
            var userId = GetCurrentUserId();

            var tagExists = await _context.Tags.AnyAsync(t => t.Id == tagId && t.UserProfileId == userId);
            if (!tagExists)
                return NotFound("Tag nie istnieje lub nie należy do użytkownika");

            var przedmioty = await _context.TagAssignments
                .Where(ta => ta.TagId == tagId && ta.EntityType == "Przedmiot" && ta.UserId == userId)
                .Join(_context.Przedmioty,
                    ta => ta.EntityId,
                    p => p.Id,
                    (ta, p) => p)
                .Select(p => new EntityDto
                {
                    Id = p.Id,
                    Nazwa = p.Nazwa,
                    Opis = p.Opis,
                    Tags = _context.TagAssignments
                        .Where(ta => ta.EntityType == "Przedmiot" && ta.EntityId == p.Id && ta.UserId == userId)
                        .Select(ta => new TagDto
                        {
                            Id = ta.Tag!.Id,
                            Name = ta.Tag.Name,
                            Color = ta.Tag.Color
                        })
                        .ToList()
                })
                .ToListAsync();

            return Ok(przedmioty);
        }

        // POST: api/przedmioty
        [HttpPost]
        public async Task<ActionResult<EntityDto>> CreatePrzedmiot(EntityDto dto)
        {
            var userId = GetCurrentUserId();

            var przedmiot = new Przedmiot
            {
                Nazwa = dto.Nazwa,
                Opis = dto.Opis,
                UserId = userId
            };

            _context.Przedmioty.Add(przedmiot);
            await _context.SaveChangesAsync();

            dto.Id = przedmiot.Id;
            dto.Tags = new List<TagDto>();

            return CreatedAtAction(nameof(GetPrzedmiot), new { id = przedmiot.Id }, dto);
        }

        // PUT: api/przedmioty/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePrzedmiot(int id, EntityDto dto)
        {
            var userId = GetCurrentUserId();

            var przedmiot = await _context.Przedmioty
                .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

            if (przedmiot == null)
                return NotFound();

            przedmiot.Nazwa = dto.Nazwa;
            przedmiot.Opis = dto.Opis;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/przedmioty/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePrzedmiot(int id)
        {
            var userId = GetCurrentUserId();

            var przedmiot = await _context.Przedmioty
                .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

            if (przedmiot == null)
                return NotFound();

            _context.Przedmioty.Remove(przedmiot);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}