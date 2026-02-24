using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace support_ticket_management_api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    Role_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roles", x => x.Role_id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    User_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Role_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.User_id);
                    table.ForeignKey(
                        name: "FK_users_roles_Role_id",
                        column: x => x.Role_id,
                        principalTable: "roles",
                        principalColumn: "Role_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tickets",
                columns: table => new
                {
                    Ticket_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Priority = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Created_By = table.Column<int>(type: "int", nullable: false),
                    Assigned_To = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tickets", x => x.Ticket_id);
                    table.ForeignKey(
                        name: "FK_tickets_users_Assigned_To",
                        column: x => x.Assigned_To,
                        principalTable: "users",
                        principalColumn: "User_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tickets_users_Created_By",
                        column: x => x.Created_By,
                        principalTable: "users",
                        principalColumn: "User_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ticketComments",
                columns: table => new
                {
                    TicketComment_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ticket_id = table.Column<int>(type: "int", nullable: false),
                    User_id = table.Column<int>(type: "int", nullable: false),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticketComments", x => x.TicketComment_id);
                    table.ForeignKey(
                        name: "FK_ticketComments_tickets_Ticket_id",
                        column: x => x.Ticket_id,
                        principalTable: "tickets",
                        principalColumn: "Ticket_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ticketComments_users_User_id",
                        column: x => x.User_id,
                        principalTable: "users",
                        principalColumn: "User_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ticketStatusLogs",
                columns: table => new
                {
                    TicketStatusLogs_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ticket_id = table.Column<int>(type: "int", nullable: false),
                    Changed_by = table.Column<int>(type: "int", nullable: false),
                    OldStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NewStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Changed_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticketStatusLogs", x => x.TicketStatusLogs_id);
                    table.ForeignKey(
                        name: "FK_ticketStatusLogs_tickets_Ticket_id",
                        column: x => x.Ticket_id,
                        principalTable: "tickets",
                        principalColumn: "Ticket_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ticketStatusLogs_users_Changed_by",
                        column: x => x.Changed_by,
                        principalTable: "users",
                        principalColumn: "User_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ticketComments_Ticket_id",
                table: "ticketComments",
                column: "Ticket_id");

            migrationBuilder.CreateIndex(
                name: "IX_ticketComments_User_id",
                table: "ticketComments",
                column: "User_id");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_Assigned_To",
                table: "tickets",
                column: "Assigned_To");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_Created_By",
                table: "tickets",
                column: "Created_By");

            migrationBuilder.CreateIndex(
                name: "IX_ticketStatusLogs_Changed_by",
                table: "ticketStatusLogs",
                column: "Changed_by");

            migrationBuilder.CreateIndex(
                name: "IX_ticketStatusLogs_Ticket_id",
                table: "ticketStatusLogs",
                column: "Ticket_id");

            migrationBuilder.CreateIndex(
                name: "IX_users_Role_id",
                table: "users",
                column: "Role_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ticketComments");

            migrationBuilder.DropTable(
                name: "ticketStatusLogs");

            migrationBuilder.DropTable(
                name: "tickets");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "roles");
        }
    }
}
