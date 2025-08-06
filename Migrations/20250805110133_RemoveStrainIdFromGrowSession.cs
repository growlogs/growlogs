using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GrowlogsApp.Migrations
{
    /// <inheritdoc />
    public partial class RemoveStrainIdFromGrowSession : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StrainName",
                table: "GrowSessions");

            migrationBuilder.DropColumn(
                name: "ThcContent",
                table: "GrowSessions");

            migrationBuilder.AddColumn<Guid>(
                name: "StrainId",
                table: "GrowSessions",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_GrowSessions_StrainId",
                table: "GrowSessions",
                column: "StrainId");

            migrationBuilder.AddForeignKey(
                name: "FK_GrowSessions_Strains_StrainId",
                table: "GrowSessions",
                column: "StrainId",
                principalTable: "Strains",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GrowSessions_Strains_StrainId",
                table: "GrowSessions");

            migrationBuilder.DropIndex(
                name: "IX_GrowSessions_StrainId",
                table: "GrowSessions");

            migrationBuilder.DropColumn(
                name: "StrainId",
                table: "GrowSessions");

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
    }
}
