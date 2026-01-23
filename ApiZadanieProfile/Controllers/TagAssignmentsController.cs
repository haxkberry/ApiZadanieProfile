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
    [Route("api/tags")]
    [ApiController]
    public class TagAssignmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TagAssignmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        // POST: api/tags/{tagId}/assign
        [HttpPost("{tagId}/assign")]
        public async Task<ActionResult<TagAssignmentDto>> AssignTag(int tagId, CreateTagAssignmentDto dto)
        {
            var userId = GetCurrentUserId();

            // Sprawdź czy tag należy do użytkownika
            var tag = await _context.Tags
                .FirstOrDefaultAsync(t => t.Id == tagId && t.UserProfileId == userId);

            if (tag == null)
                return NotFound("Tag nie istnieje lub nie należy do użytkownika");

            // Walidacja EntityType
            var validEntityTypes = new[] { "Roslina", "Zwierze", "Przedmiot" };
            if (!validEntityTypes.Contains(dto.EntityType))
                return BadRequest("Nieprawidłowy typ encji. Dozwolone: Roslina, Zwierze, Przedmiot");

            // Sprawdź czy encja istnieje i należy do użytkownika
            var entityExists = dto.EntityType switch
            {
                "Roslina" => await _context.Rosliny.AnyAsync(r => r.Id == dto.EntityId && r.UserId == userId),
                "Zwierze" => await _context.Zwierzeta.AnyAsync(z => z.Id == dto.EntityId && z.UserId == userId),
                "Przedmiot" => await _context.Przedmioty.AnyAsync(p => p.Id == dto.EntityId && p.UserId == userId),
                _ => false
            };

            if (!entityExists)
                return NotFound("Encja nie istnieje lub nie należy do użytkownika");

            // Sprawdź czy przypisanie już istnieje
            var existingAssignment = await _context.TagAssignments
                .FirstOrDefaultAsync(ta =>
                    ta.TagId == tagId &&
                    ta.EntityType == dto.EntityType &&
                    ta.EntityId == dto.EntityId &&
                    ta.UserId == userId);

            if (existingAssignment != null)
                return Conflict("Tag jest już przypisany do tej encji");

            // Utwórz nowe przypisanie
            var assignment = new TagAssignment
            {
                TagId = tagId,
                EntityType = dto.EntityType,
                EntityId = dto.EntityId,
                UserId = userId
            };

            _context.TagAssignments.Add(assignment);
            await _context.SaveChangesAsync();

            // Załaduj tag dla odpowiedzi
            await _context.Entry(assignment).Reference(a => a.Tag).LoadAsync();

            return CreatedAtAction(nameof(GetTagsForEntity),
                new { entityType = dto.EntityType, entityId = dto.EntityId },
                MapToDto(assignment));
        }

        // DELETE: api/tags/{tagId}/assignments/{assignmentId}
        [HttpDelete("{tagId}/assignments/{assignmentId}")]
        public async Task<IActionResult> DeleteAssignment(int tagId, int assignmentId)
        {
            var userId = GetCurrentUserId();

            var assignment = await _context.TagAssignments
                .FirstOrDefaultAsync(ta =>
                    ta.Id == assignmentId &&
                    ta.TagId == tagId &&
                    ta.UserId == userId);

            if (assignment == null)
                return NotFound("Przypisanie nie istnieje lub nie należy do użytkownika");

            _context.TagAssignments.Remove(assignment);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/tags/for-entity?entityType=Roslina&entityId=1
        [HttpGet("for-entity")]
        public async Task<ActionResult<IEnumerable<TagDto>>> GetTagsForEntity(
            [FromQuery] string entityType,
            [FromQuery] int entityId)
        {
            var userId = GetCurrentUserId();

            // Walidacja EntityType
            var validEntityTypes = new[] { "Roslina", "Zwierze", "Przedmiot" };
            if (!validEntityTypes.Contains(entityType))
                return BadRequest("Nieprawidłowy typ encji");

            // Sprawdź czy encja należy do użytkownika
            var entityExists = entityType switch
            {
                "Roslina" => await _context.Rosliny.AnyAsync(r => r.Id == entityId && r.UserId == userId),
                "Zwierze" => await _context.Zwierzeta.AnyAsync(z => z.Id == entityId && z.UserId == userId),
                "Przedmiot" => await _context.Przedmioty.AnyAsync(p => p.Id == entityId && p.UserId == userId),
                _ => false
            };

            if (!entityExists)
                return NotFound("Encja nie istnieje lub nie należy do użytkownika");

            // Pobierz tagi
            var tags = await _context.TagAssignments
                .Where(ta =>
                    ta.EntityType == entityType &&
                    ta.EntityId == entityId &&
                    ta.UserId == userId)
                .Include(ta => ta.Tag)
                .Select(ta => new TagDto
                {
                    Id = ta.Tag!.Id,
                    Name = ta.Tag.Name,
                    Color = ta.Tag.Color
                })
                .ToListAsync();

            return Ok(tags);
        }

        private static TagAssignmentDto MapToDto(TagAssignment assignment)
        {
            return new TagAssignmentDto
            {
                Id = assignment.Id,
                TagId = assignment.TagId,
                EntityType = assignment.EntityType,
                EntityId = assignment.EntityId,
                Tag = assignment.Tag != null ? new TagDto
                {
                    Id = assignment.Tag.Id,
                    Name = assignment.Tag.Name,
                    Color = assignment.Tag.Color
                } : null
            };
        }
    }
}
