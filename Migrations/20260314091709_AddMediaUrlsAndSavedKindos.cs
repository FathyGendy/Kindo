using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kindo_.Migrations
{
    /// <inheritdoc />
    public partial class AddMediaUrlsAndSavedKindos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PhotoUrl",
                table: "Kindos");

            migrationBuilder.AddColumn<string>(
                name: "MediaUrls",
                table: "Kindos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.CreateTable(
                name: "SavedKindos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    KindoActId = table.Column<int>(type: "int", nullable: false),
                    SavedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SavedKindos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SavedKindos_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SavedKindos_Kindos_KindoActId",
                        column: x => x.KindoActId,
                        principalTable: "Kindos",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_SavedKindos_KindoActId",
                table: "SavedKindos",
                column: "KindoActId");

            migrationBuilder.CreateIndex(
                name: "IX_SavedKindos_UserId_KindoActId",
                table: "SavedKindos",
                columns: new[] { "UserId", "KindoActId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SavedKindos");

            migrationBuilder.DropColumn(
                name: "MediaUrls",
                table: "Kindos");

            migrationBuilder.AddColumn<string>(
                name: "PhotoUrl",
                table: "Kindos",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }
    }
}
