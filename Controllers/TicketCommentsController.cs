using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using support_ticket_management_api.Data;
using support_ticket_management_api.Models;


namespace support_ticket_management_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketCommentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public TicketCommentsController(AppDbContext context)
        {
            _context = context;
        }

        // GET : api/Ticket
        [HttpGet]
        public async Task<IActionResult> GetAllTickets()
        {
            var ticketComments = await _context.ticketComments.ToListAsync();
            return Ok(ticketComments);
        }

        // DELETE : api/Ticket/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var existTicketComment = await _context.ticketComments.FindAsync(id);
            if (existTicketComment == null)
                return NotFound(new { message = "Ticket comment not found..." });

            _context.ticketComments.Remove(existTicketComment);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Ticket comment deleted..." });
        }

        // PUT : api/tickets/comments/{id}
        [HttpPut("comment/{id}")]
        public async Task<IActionResult> UpdateTicketAssign(int id, TicketComments ticketComment)
        {
            var existTicketComment = await _context.ticketComments.FindAsync(id);
            if (existTicketComment == null)
                return NotFound();
            
            existTicketComment.Ticket_id = ticketComment.Ticket_id;
            existTicketComment.User_id = ticketComment.User_id;
            existTicketComment.Comments = ticketComment.Comments;
            

            await _context.SaveChangesAsync();
            return Ok(new { message = "Ticked comment assigned..." });
        }

        [HttpPost]
        public async Task<IActionResult> CreateTicket(TicketComments ticketComment)
        {
            bool existTicketComment = await _context.ticketComments.AnyAsync(t => t.TicketComment_id == ticketComment.TicketComment_id);
            if (existTicketComment)
                return BadRequest(new { message = "Ticket comment already exist..." });

            _context.ticketComments.Add(ticketComment);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Ticket comment created..." });
        }
    }
}