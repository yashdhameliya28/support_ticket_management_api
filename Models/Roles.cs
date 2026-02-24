using System.ComponentModel.DataAnnotations;

namespace support_ticket_management_api.Models
{
    public class Roles
    {
        [Key]
        public int Role_id {get; set;}


        [Required]
        public string Name {get; set;}
    }
}