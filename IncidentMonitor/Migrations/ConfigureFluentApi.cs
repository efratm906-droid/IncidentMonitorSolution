using Microsoft.EntityFrameworkCore.Migrations;
using DAL;
#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IncidentMonitor.Migrations;

/// <inheritdoc />
public partial class ConfigureFluentApi : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Engineers_NotificationChannels_PreferredChannelId",
            table: "Engineers");

        migrationBuilder.DropForeignKey(
            name: "FK_Incidents_Services_ServiceId",
            table: "Incidents");

        migrationBuilder.AlterColumn<string>(
            name: "Status",
            table: "Incidents",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "Open",
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.InsertData(
            table: "NotificationChannels",
            columns: new[] { "Id", "IsEnabled", "Name" },
            values: new object[,]
            {
                { 1, true, "Email" },
                { 2, true, "Slack" },
                { 3, false, "SMS" }
            });

        migrationBuilder.AddCheckConstraint(
            name: "CK_Incidents_Severity",
            table: "Incidents",
            sql: "[Severity] IN (1, 2, 3)");

        migrationBuilder.CreateIndex(
            name: "IX_Engineers_Email",
            table: "Engineers",
            column: "Email",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Engineers_NotificationChannels_PreferredChannelId",
            table: "Engineers",
            column: "PreferredChannelId",
            principalTable: "NotificationChannels",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);

        migrationBuilder.AddForeignKey(
            name: "FK_Incidents_Services_ServiceId",
            table: "Incidents",
            column: "ServiceId",
            principalTable: "Services",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Engineers_NotificationChannels_PreferredChannelId",
            table: "Engineers");

        migrationBuilder.DropForeignKey(
            name: "FK_Incidents_Services_ServiceId",
            table: "Incidents");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Incidents_Severity",
            table: "Incidents");

        migrationBuilder.DropIndex(
            name: "IX_Engineers_Email",
            table: "Engineers");

        migrationBuilder.DeleteData(
            table: "NotificationChannels",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "NotificationChannels",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "NotificationChannels",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.AlterColumn<string>(
            name: "Status",
            table: "Incidents",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)",
            oldDefaultValue: "Open");

        migrationBuilder.AddForeignKey(
            name: "FK_Engineers_NotificationChannels_PreferredChannelId",
            table: "Engineers",
            column: "PreferredChannelId",
            principalTable: "NotificationChannels",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Incidents_Services_ServiceId",
            table: "Incidents",
            column: "ServiceId",
            principalTable: "Services",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}