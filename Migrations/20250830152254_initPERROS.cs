using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lección_Pluas.Migrations
{
    /// <inheritdoc />
    public partial class initPERROS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Perros",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOMBRE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RAZA = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    COLOR = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EDAD = table.Column<int>(type: "int", maxLength: 100, nullable: false),
                    FECHANACIMIENTO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PESO = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Perros", x => x.ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Perros");
        }
    }
}
