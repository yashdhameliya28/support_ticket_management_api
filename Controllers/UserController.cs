using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using support_ticket_management_api.Data;
using support_ticket_management_api.Models;


namespace support_ticket_management_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;
        public UserController(AppDbContext context)
        {
            _context = context;
        }


        // GET : api/User
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.users.ToListAsync();
            return Ok(users);
        }

        // POST : api/User
        [HttpPost]
        public async Task<IActionResult> CreateUser(Users user)
        {
            bool exist = await _context.users.AnyAsync(u => u.UserName == user.UserName);
            if(exist) 
                return BadRequest("User already exist...");
            
            _context.users.Add(user);
            await _context.SaveChangesAsync();
            return Ok(new { message = "User craeted successfully..." });
        }
    }   
}