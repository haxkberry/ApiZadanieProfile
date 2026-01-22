using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiZadanieProfile.Data;
using ApiZadanieProfile.DTOs;
using ApiZadanieProfile.Models;

namespace ApiZadanieProfile.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserProfilesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UserProfilesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/UserProfiles
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserProfileDto>>> GetUserProfiles()
        {
            var profiles = await _context.UserProfiles
                .Include(p => p.Tags)
                .ToListAsync();

            return Ok(profiles.Select(p => MapToDto(p)));
        }

        // GET: api/UserProfiles/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserProfileDto>> GetUserProfile(int id)
        {
            var profile = await _context.UserProfiles
                .Include(p => p.Tags)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (profile == null)
                return NotFound();

            return Ok(MapToDto(profile));
        }

        // POST: api/UserProfiles
        [HttpPost]
        public async Task<ActionResult<UserProfileDto>> CreateUserProfile(CreateUserProfileDto dto)
        {
            if (!Enum.TryParse<SubscriptionType>(dto.SubscriptionType, out var subscriptionType))
                return BadRequest("Invalid subscription type. Use 'Free' or 'Paid'.");

            var profile = new UserProfile
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                HomeName = string.IsNullOrWhiteSpace(dto.HomeName) ? "dom" : dto.HomeName,
                Address = dto.Address,
                SubscriptionType = subscriptionType
            };

            _context.UserProfiles.Add(profile);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUserProfile), new { id = profile.Id }, MapToDto(profile));
        }

        // PUT: api/UserProfiles/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUserProfile(int id, UpdateUserProfileDto dto)
        {
            var profile = await _context.UserProfiles.FindAsync(id);
            if (profile == null)
                return NotFound();

            if (!string.IsNullOrEmpty(dto.FirstName))
                profile.FirstName = dto.FirstName;

            if (!string.IsNullOrEmpty(dto.LastName))
                profile.LastName = dto.LastName;

            if (!string.IsNullOrEmpty(dto.Email))
                profile.Email = dto.Email;

            if (!string.IsNullOrEmpty(dto.HomeName))
                profile.HomeName = dto.HomeName;

            if (dto.Address != null)
                profile.Address = dto.Address;

            if (!string.IsNullOrEmpty(dto.SubscriptionType))
            {
                if (Enum.TryParse<SubscriptionType>(dto.SubscriptionType, out var subscriptionType))
                    profile.SubscriptionType = subscriptionType;
                else
                    return BadRequest("Invalid subscription type. Use 'Free' or 'Paid'.");
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/UserProfiles/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserProfile(int id)
        {
            var profile = await _context.UserProfiles.FindAsync(id);
            if (profile == null)
                return NotFound();

            _context.UserProfiles.Remove(profile);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private static UserProfileDto MapToDto(UserProfile profile)
        {
            return new UserProfileDto
            {
                Id = profile.Id,
                FirstName = profile.FirstName,
                LastName = profile.LastName,
                Email = profile.Email,
                HomeName = profile.HomeName,
                Address = profile.Address,
                SubscriptionType = profile.SubscriptionType.ToString(),
                Tags = profile.Tags.Select(t => new TagDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Color = t.Color
                }).ToList()
            };
        }
    }
}