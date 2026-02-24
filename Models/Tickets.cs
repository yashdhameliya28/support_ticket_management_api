using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;

namespace support_ticket_management_api.Models
{
    public class Tickets
    {
        [Key]
        public int Ticket_id {get; set;}
        [Required]
        public string Title {get; set;}
        [Required]
        public string Description {get; set;}
        [Required]
        public string Status {get; set;}
        public string Priority {get; set;} 

        public DateTime CreatedAt {get; set; } = DateTime.Now;

        public int Created_By { get; set; }
        [ForeignKey(nameof(Created_By))]
        public Users? CreatedBy { get; set; }

        public int Assigned_To { get; set; }
        [ForeignKey(nameof(Assigned_To))]
        public Users? AssignedTo { get; set; }

    }
}