using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GrowlogsApp.Migrations
{
    /// <inheritdoc />
    public partial class ExtendStrainProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Genetics",
                table: "Strains",
                newName: "THC");

            migrationBuilder.AddColumn<string>(
                name: "CBD",
                table: "Strains",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<List<string>>(
                name: "Effects",
                table: "Strains",
                type: "text[]",
                nullable: true);

            migrationBuilder.AddColumn<List<string>>(
                name: "Flavors",
                table: "Strains",
                type: "text[]",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IndicaRatio",
                table: "Strains",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SativaRatio",
                table: "Strains",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CBD",
                table: "Strains");

            migrationBuilder.DropColumn(
                name: "Effects",
                table: "Strains");

            migrationBuilder.DropColumn(
                name: "Flavors",
                table: "Strains");

            migrationBuilder.DropColumn(
                name: "IndicaRatio",
                table: "Strains");

            migrationBuilder.DropColumn(
                name: "SativaRatio",
                table: "Strains");

            migrationBuilder.RenameColumn(
                name: "THC",
                table: "Strains",
                newName: "Genetics");
        }
    }
}
