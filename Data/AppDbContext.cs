using Microsoft.EntityFrameworkCore;
using support_ticket_management_api.Models;

namespace support_ticket_management_api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}

        public DbSet<Roles> roles {get; set;}
        
        public DbSet<Tickets> tickets {get; set; }

        public DbSet<Users> users {get; set;}

        public DbSet<TicketComments> ticketComments {get; set;}

        public DbSet<TicketStatusLogs> ticketStatusLogs {get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);   

            modelBuilder.Entity<Tickets>()
                .HasOne(t => t.CreatedBy)
                .WithMany()
                .HasForeignKey(t => t.Created_By)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Tickets>()
                .HasOne(t => t.AssignedTo)
                .WithMany()
                .HasForeignKey(t => t.Assigned_To)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}