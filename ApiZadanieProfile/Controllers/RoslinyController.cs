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
    public class RoslinyController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RoslinyController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        // GET: api/rosliny
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EntityDto>>> GetRosliny()
        {
            var userId = GetCurrentUserId();

            var rosliny = await _context.Rosliny
                .Where(r => r.UserId == userId)
                .Select(r => new EntityDto
                {
                    Id = r.Id,
                    Nazwa = r.Nazwa,
                    Opis = r.Opis,
                    Tags = _context.TagAssignments
                        .Where(ta => ta.EntityType == "Roslina" && ta.EntityId == r.Id && ta.UserId == userId)
                        .Select(ta => new TagDto
                        {
                            Id = ta.Tag!.Id,
                            Name = ta.Tag.Name,
                            Color = ta.Tag.Color
                        })
                        .ToList()
                })
                .ToListAsync();

            return Ok(rosliny);
        }

        // GET: api/rosliny/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EntityDto>> GetRoslina(int id)
        {
            var userId = GetCurrentUserId();

            var roslina = await _context.Rosliny
                .Where(r => r.Id == id && r.UserId == userId)
                .Select(r => new EntityDto
                {
                    Id = r.Id,
                    Nazwa = r.Nazwa,
                    Opis = r.Opis,
                    Tags = _context.TagAssignments
                        .Where(ta => ta.EntityType == "Roslina" && ta.EntityId == r.Id && ta.UserId == userId)
                        .Select(ta => new TagDto
                        {
                            Id = ta.Tag!.Id,
                            Name = ta.Tag.Name,
                            Color = ta.Tag.Color
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (roslina == null)
                return NotFound();

            return Ok(roslina);
        }

        // GET: api/rosliny/by-tag/5
        [HttpGet("by-tag/{tagId}")]
        public async Task<ActionResult<IEnumerable<EntityDto>>> GetRoslinyByTag(int tagId)
        {
            var userId = GetCurrentUserId();

            // Sprawdź czy tag należy do użytkownika
            var tagExists = await _context.Tags.AnyAsync(t => t.Id == tagId && t.UserProfileId == userId);
            if (!tagExists)
                return NotFound("Tag nie istnieje lub nie należy do użytkownika");

            var rosliny = await _context.TagAssignments
                .Where(ta => ta.TagId == tagId && ta.EntityType == "Roslina" && ta.UserId == userId)
                .Join(_context.Rosliny,
                    ta => ta.EntityId,
                    r => r.Id,
                    (ta, r) => r)
                .Select(r => new EntityDto
                {
                    Id = r.Id,
                    Nazwa = r.Nazwa,
                    Opis = r.Opis,
                    Tags = _context.TagAssignments
                        .Where(ta => ta.EntityType == "Roslina" && ta.EntityId == r.Id && ta.UserId == userId)
                        .Select(ta => new TagDto
                        {
                            Id = ta.Tag!.Id,
                            Name = ta.Tag.Name,
                            Color = ta.Tag.Color
                        })
                        .ToList()
                })
                .ToListAsync();

            return Ok(rosliny);
        }

        // POST: api/rosliny
        [HttpPost]
        public async Task<ActionResult<EntityDto>> CreateRoslina(EntityDto dto)
        {
            var userId = GetCurrentUserId();

            var roslina = new Roslina
            {
                Nazwa = dto.Nazwa,
                Opis = dto.Opis,
                UserId = userId
            };

            _context.Rosliny.Add(roslina);
            await _context.SaveChangesAsync();

            dto.Id = roslina.Id;
            dto.Tags = new List<TagDto>();

            return CreatedAtAction(nameof(GetRoslina), new { id = roslina.Id }, dto);
        }

        // PUT: api/rosliny/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoslina(int id, EntityDto dto)
        {
            var userId = GetCurrentUserId();

            var roslina = await _context.Rosliny
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

            if (roslina == null)
                return NotFound();

            roslina.Nazwa = dto.Nazwa;
            roslina.Opis = dto.Opis;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/rosliny/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoslina(int id)
        {
            var userId = GetCurrentUserId();

            var roslina = await _context.Rosliny
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

            if (roslina == null)
                return NotFound();

            _context.Rosliny.Remove(roslina);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
