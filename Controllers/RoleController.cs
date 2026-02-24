using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using support_ticket_management_api.Data;
using support_ticket_management_api.Models;


namespace support_ticket_management_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly AppDbContext _context;
        public RoleController(AppDbContext context)
        {
            _context = context;
        }


        // GET : api/Role
        [HttpGet]
        public async Task<IActionResult> GetAllRoles()
        {
            var roles = await _context.roles.ToListAsync();
            return Ok(roles);
        }

        // POST : api/Role
        [HttpPost]
        public async Task<IActionResult> CreateUser(Roles role)
        {
            bool exist = await _context.roles.AnyAsync(u => u.Name == role.Name);
            if(exist) 
                return BadRequest("User already exist...");
            
            _context.roles.Add(role);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Role craeted successfully..." });
        }
    }   
}