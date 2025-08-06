using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GrowlogsApp.Migrations
{
    /// <inheritdoc />
    public partial class AddGrowDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "GrowSessions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StrainName",
                table: "GrowSessions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ThcContent",
                table: "GrowSessions",
                type: "double precision",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Notes",
                table: "GrowSessions");

            migrationBuilder.DropColumn(
                name: "StrainName",
                table: "GrowSessions");

            migrationBuilder.DropColumn(
                name: "ThcContent",
                table: "GrowSessions");
        }
    }
}
