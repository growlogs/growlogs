using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GrowlogsApp.Migrations
{
    /// <inheritdoc />
    public partial class ChangeDatabaseStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.CreateTable(
                name: "Plants",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Strain = table.Column<string>(type: "text", nullable: false),
                    GerminationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GrowSessionId = table.Column<Guid>(type: "uuid", nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Plants_GrowSessions_GrowSessionId",
                        column: x => x.GrowSessionId,
                        principalTable: "GrowSessions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Plants_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Plants_GrowSessionId",
                table: "Plants",
                column: "GrowSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_Plants_UserId",
                table: "Plants",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Plants");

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
    }
}
