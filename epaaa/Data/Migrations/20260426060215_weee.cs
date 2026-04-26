using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace epaaa.Data.Migrations
{
    /// <inheritdoc />
    public partial class weee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Mascota",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreMascota = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TipoEspecie = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EdadMascota = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NombreDuenio = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mascota", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Mascota");
        }
    }
}
