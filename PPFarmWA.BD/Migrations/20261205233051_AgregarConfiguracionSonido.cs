using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PPFarmWA.BD.Migrations
{
    /// <inheritdoc />
    public partial class AgregarConfiguracionSonido : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Configuraciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JugadorId = table.Column<int>(type: "int", nullable: false),
                    VolumenGeneral = table.Column<int>(type: "int", nullable: false),
                    VolumenEfectos = table.Column<int>(type: "int", nullable: false),
                    VolumenMusica = table.Column<int>(type: "int", nullable: false),
                    Silenciado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Configuraciones", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Configuraciones_JugadorId",
                table: "Configuraciones",
                column: "JugadorId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Configuraciones");
        }
    }
}
