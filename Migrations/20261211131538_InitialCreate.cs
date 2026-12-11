using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuickRecipesApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Utilizator",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nume = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Parola = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utilizator", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Reteta",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UtilizatorId = table.Column<Guid>(type: "uuid", nullable: false),
                    NumeReteta = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    DescriereReteta = table.Column<string>(type: "character varying(4096)", maxLength: 4096, nullable: false),
                    IngredienteReteta = table.Column<string>(type: "character varying(4096)", maxLength: 4096, nullable: false),
                    Categorie = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reteta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reteta_Utilizator_UtilizatorId",
                        column: x => x.UtilizatorId,
                        principalTable: "Utilizator",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Reteta_UtilizatorId",
                table: "Reteta",
                column: "UtilizatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Utilizator_Nume",
                table: "Utilizator",
                column: "Nume",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reteta");

            migrationBuilder.DropTable(
                name: "Utilizator");
        }
    }
}
