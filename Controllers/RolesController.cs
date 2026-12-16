using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace SecureAPI_JWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public RolesController(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        // POST api/Roles/create?name=admin
        [HttpPost("create")]
        public async Task<IActionResult> CreateRoleAsync([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Role name is required");

            name = name.Trim();

            if (await _roleManager.RoleExistsAsync(name))
                return Conflict("Role already exists");

            IdentityResult result;

            try
            {
                result = await _roleManager.CreateAsync(new IdentityRole(name));
            }
            catch (DbUpdateException)
            {
                if (await _roleManager.RoleExistsAsync(name))
                    return Conflict("Role already exists");

                throw;
            }

            if (!result.Succeeded)
                return BadRequest(result.Errors.Select(e => e.Description));

            return Ok(new { message = $"Role '{name}' created" });
        }

        // GET api/Roles  → liste des rôles existants
        [HttpGet]
        public async Task<IActionResult> GetRolesAsync()
        {
            var roles = await _roleManager.Roles
                .Select(r => new { r.Id, r.Name })
                .ToListAsync();

            return Ok(roles);
        }
    }
}