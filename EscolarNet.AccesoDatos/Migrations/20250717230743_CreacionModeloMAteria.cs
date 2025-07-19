using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EscolarNet.Data.Migrations
{
    /// <inheritdoc />
    public partial class CreacionModeloMAteria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "materias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre_Materia = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nombre_Carrera = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tipo_Materia = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cuatrimestre_Materia = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_materias", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "materias");
        }
    }
}
