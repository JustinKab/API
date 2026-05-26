using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api_Paiement.Migrations
{
    public partial class CreateInitial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "paie",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    montant = table.Column<double>(type: "float", nullable: false),
                    unitMon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    motif = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    datPaie = table.Column<DateTime>(type: "datetime2", nullable: false),
                    nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    postn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    pren = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_paie", x => x.id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "paie");
        }
    }
}
