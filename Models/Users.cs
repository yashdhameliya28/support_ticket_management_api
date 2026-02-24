using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;

namespace support_ticket_management_api.Models
{
    public class Users
    {
        [Key]
        public int User_id {get; set;}
        [Required]
        public string UserName {get; set;}
        [Required]
        public string Email {get; set;}
        [Required]
        public string Password {get; set;}
        public DateTime CreatedAt {get; set;} = DateTime.Now;

        public int Role_id { get; set; }
        [ForeignKey(nameof(Role_id))]
        public Roles? RoleID { get; set; }

    }
}