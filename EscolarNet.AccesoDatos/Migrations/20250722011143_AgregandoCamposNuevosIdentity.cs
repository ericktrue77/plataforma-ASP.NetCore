using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EscolarNet.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregandoCamposNuevosIdentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_materias",
                table: "materias");

            migrationBuilder.RenameTable(
                name: "materias",
                newName: "Materias");

            migrationBuilder.AddColumn<string>(
                name: "Carrera",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "AspNetUsers",
                type: "nvarchar(21)",
                maxLength: 21,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Periodo",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Materias",
                table: "Materias",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Materias",
                table: "Materias");

            migrationBuilder.DropColumn(
                name: "Carrera",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Periodo",
                table: "AspNetUsers");

            migrationBuilder.RenameTable(
                name: "Materias",
                newName: "materias");

            migrationBuilder.AddPrimaryKey(
                name: "PK_materias",
                table: "materias",
                column: "Id");
        }
    }
}
