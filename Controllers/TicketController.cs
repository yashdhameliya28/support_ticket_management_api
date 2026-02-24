using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using support_ticket_management_api.Data;
using support_ticket_management_api.Models;


namespace support_ticket_management_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController : ControllerBase
    {
        private readonly AppDbContext _context;
        public TicketController(AppDbContext context)
        {
            _context = context;
        }

        // GET : api/Ticket
        [HttpGet]
        public async Task<IActionResult> GetAllTickets()
        {
            var tickets = await _context.tickets.ToListAsync();
            return Ok(tickets);
        }

        // DELETE : api/Ticket/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var existTicket = await _context.tickets.FindAsync(id);
            if (existTicket == null)
                return NotFound(new { message = "Ticket not found..." });

            _context.tickets.Remove(existTicket);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Ticket deleted..." });
        }

        // PUT : api/tickets/assign/{id}
        [HttpPut("assign/{id}")]
        public async Task<IActionResult> UpdateTicketAssign(int id, Tickets ticket)
        {
            var existTicket = await _context.tickets.FindAsync(id);
            if (existTicket == null)
                return NotFound();

            existTicket.Title = ticket.Title;
            existTicket.Description = ticket.Description;
            existTicket.Status = ticket.Status;
            existTicket.Priority = ticket.Priority;
            existTicket.Created_By = ticket.Created_By;
            existTicket.Assigned_To = ticket.Assigned_To;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Ticked assigned..." });
        }

        [HttpPut("status/{id}")]
        public async Task<IActionResult> UpdateTicketStatus(int id, Tickets ticket)
        {
            var existTicket = await _context.tickets.FindAsync(id);
            if (existTicket == null)
                return NotFound();

            existTicket.Title = ticket.Title;
            existTicket.Description = ticket.Description;
            existTicket.Status = ticket.Status;
            existTicket.Priority = ticket.Priority;
            existTicket.Created_By = ticket.Created_By;
            existTicket.Assigned_To = ticket.Assigned_To;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Ticked status changed..." });
        }

        [HttpPost]
        public async Task<IActionResult> CreateTicket(Tickets ticket)
        {
            bool existTicket = await _context.tickets.AnyAsync(t => t.Title == ticket.Title);
            if (existTicket)
                return BadRequest(new { message = "Ticket already exist..." });

            _context.tickets.Add(ticket);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Ticket created..." });
        }
    }
}