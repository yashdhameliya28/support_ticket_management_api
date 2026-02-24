using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;

namespace support_ticket_management_api.Models
{
    public class TicketComments
    {
        [Key]
        public int TicketComment_id {get; set;}
        
        [Required]
        public int Ticket_id {get; set;}
        [ForeignKey(nameof(Ticket_id))]
        public Tickets? TicketId {get; set;}
        
        [Required]
        public int User_id {get; set;}
        [ForeignKey(nameof(User_id))]
        public Users? UserId {get; set;}


        [Required]
        public string Comments {get; set;}

        public DateTime Created_at {get; set; } = DateTime.Now;

    }
}