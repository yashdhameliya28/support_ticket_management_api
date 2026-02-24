using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;

namespace support_ticket_management_api.Models
{
    public class TicketStatusLogs
    {
        [Key]
        public int TicketStatusLogs_id {get; set;}
        
        [Required]
        public int Ticket_id {get; set;}
        [ForeignKey(nameof(Ticket_id))]
        public Tickets? TicketId {get; set;}
        
        [Required]
        public int Changed_by {get; set;}
        [ForeignKey(nameof(Changed_by))]
        public Users? ChangedBy {get; set;}


        [Required]
        public string OldStatus {get; set;}

        [Required]
        public string NewStatus {get; set;}

        public DateTime Changed_at {get; set; } = DateTime.Now;

    }
}