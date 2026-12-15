using Microsoft.EntityFrameworkCore.Migrations;
using DAL;
#nullable disable

namespace IncidentMonitor.Migrations;

/// <inheritdoc />
public partial class AddNotificationChannels : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "PreferredChannelId",
            table: "Engineers",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "SlackHandle",
            table: "Engineers",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "NotificationChannels",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsEnabled = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_NotificationChannels", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Engineers_PreferredChannelId",
            table: "Engineers",
            column: "PreferredChannelId");

        migrationBuilder.AddForeignKey(
            name: "FK_Engineers_NotificationChannels_PreferredChannelId",
            table: "Engineers",
            column: "PreferredChannelId",
            principalTable: "NotificationChannels",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Engineers_NotificationChannels_PreferredChannelId",
            table: "Engineers");

        migrationBuilder.DropTable(
            name: "NotificationChannels");

        migrationBuilder.DropIndex(
            name: "IX_Engineers_PreferredChannelId",
            table: "Engineers");

        migrationBuilder.DropColumn(
            name: "PreferredChannelId",
            table: "Engineers");

        migrationBuilder.DropColumn(
            name: "SlackHandle",
            table: "Engineers");
    }
}