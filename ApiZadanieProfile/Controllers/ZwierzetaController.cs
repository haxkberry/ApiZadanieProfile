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
    public class ZwierzetaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ZwierzetaController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        // GET: api/zwierzeta
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EntityDto>>> GetZwierzeta()
        {
            var userId = GetCurrentUserId();

            var zwierzeta = await _context.Zwierzeta
                .Where(z => z.UserId == userId)
                .Select(z => new EntityDto
                {
                    Id = z.Id,
                    Nazwa = z.Nazwa,
                    Opis = z.Opis,
                    Tags = _context.TagAssignments
                        .Where(ta => ta.EntityType == "Zwierze" && ta.EntityId == z.Id && ta.UserId == userId)
                        .Select(ta => new TagDto
                        {
                            Id = ta.Tag!.Id,
                            Name = ta.Tag.Name,
                            Color = ta.Tag.Color
                        })
                        .ToList()
                })
                .ToListAsync();

            return Ok(zwierzeta);
        }

        // GET: api/zwierzeta/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EntityDto>> GetZwierze(int id)
        {
            var userId = GetCurrentUserId();

            var zwierze = await _context.Zwierzeta
                .Where(z => z.Id == id && z.UserId == userId)
                .Select(z => new EntityDto
                {
                    Id = z.Id,
                    Nazwa = z.Nazwa,
                    Opis = z.Opis,
                    Tags = _context.TagAssignments
                        .Where(ta => ta.EntityType == "Zwierze" && ta.EntityId == z.Id && ta.UserId == userId)
                        .Select(ta => new TagDto
                        {
                            Id = ta.Tag!.Id,
                            Name = ta.Tag.Name,
                            Color = ta.Tag.Color
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (zwierze == null)
                return NotFound();

            return Ok(zwierze);
        }

        // GET: api/zwierzeta/by-tag/5
        [HttpGet("by-tag/{tagId}")]
        public async Task<ActionResult<IEnumerable<EntityDto>>> GetZwierzetaByTag(int tagId)
        {
            var userId = GetCurrentUserId();

            var tagExists = await _context.Tags.AnyAsync(t => t.Id == tagId && t.UserProfileId == userId);
            if (!tagExists)
                return NotFound("Tag nie istnieje lub nie należy do użytkownika");

            var zwierzeta = await _context.TagAssignments
                .Where(ta => ta.TagId == tagId && ta.EntityType == "Zwierze" && ta.UserId == userId)
                .Join(_context.Zwierzeta,
                    ta => ta.EntityId,
                    z => z.Id,
                    (ta, z) => z)
                .Select(z => new EntityDto
                {
                    Id = z.Id,
                    Nazwa = z.Nazwa,
                    Opis = z.Opis,
                    Tags = _context.TagAssignments
                        .Where(ta => ta.EntityType == "Zwierze" && ta.EntityId == z.Id && ta.UserId == userId)
                        .Select(ta => new TagDto
                        {
                            Id = ta.Tag!.Id,
                            Name = ta.Tag.Name,
                            Color = ta.Tag.Color
                        })
                        .ToList()
                })
                .ToListAsync();

            return Ok(zwierzeta);
        }

        // POST: api/zwierzeta
        [HttpPost]
        public async Task<ActionResult<EntityDto>> CreateZwierze(EntityDto dto)
        {
            var userId = GetCurrentUserId();

            var zwierze = new Zwierze
            {
                Nazwa = dto.Nazwa,
                Opis = dto.Opis,
                UserId = userId
            };

            _context.Zwierzeta.Add(zwierze);
            await _context.SaveChangesAsync();

            dto.Id = zwierze.Id;
            dto.Tags = new List<TagDto>();

            return CreatedAtAction(nameof(GetZwierze), new { id = zwierze.Id }, dto);
        }

        // PUT: api/zwierzeta/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateZwierze(int id, EntityDto dto)
        {
            var userId = GetCurrentUserId();

            var zwierze = await _context.Zwierzeta
                .FirstOrDefaultAsync(z => z.Id == id && z.UserId == userId);

            if (zwierze == null)
                return NotFound();

            zwierze.Nazwa = dto.Nazwa;
            zwierze.Opis = dto.Opis;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/zwierzeta/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteZwierze(int id)
        {
            var userId = GetCurrentUserId();

            var zwierze = await _context.Zwierzeta
                .FirstOrDefaultAsync(z => z.Id == id && z.UserId == userId);

            if (zwierze == null)
                return NotFound();

            _context.Zwierzeta.Remove(zwierze);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
