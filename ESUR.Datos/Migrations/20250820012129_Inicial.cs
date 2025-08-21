using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ESUR.Datos.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TBL_PUBLICACIONES",
                columns: table => new
                {
                    ID_PUBLICACION = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TIPO_PROPIEDAD = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TIPO_OPERACION = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DESCRIPCION = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    AMBIENTES = table.Column<int>(type: "int", nullable: false),
                    M2 = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    ANTIGUEDAD = table.Column<int>(type: "int", nullable: false),
                    LATITUD = table.Column<decimal>(type: "decimal(9,6)", nullable: false),
                    LONGITUD = table.Column<decimal>(type: "decimal(9,6)", nullable: false),
                    ACTIVO = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBL_PUBLICACIONES", x => x.ID_PUBLICACION);
                });

            migrationBuilder.CreateTable(
                name: "TBL_PUBLICACION_IMAGENES",
                columns: table => new
                {
                    ID_IMAGEN = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    URL = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                    ID_PUBLICACION = table.Column<int>(type: "int", nullable: false),
                    ACTIVO = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBL_PUBLICACION_IMAGENES", x => x.ID_IMAGEN);
                    table.ForeignKey(
                        name: "FK_TBL_PUBLICACION_IMAGENES_TBL_PUBLICACIONES_ID_PUBLICACION",
                        column: x => x.ID_PUBLICACION,
                        principalTable: "TBL_PUBLICACIONES",
                        principalColumn: "ID_PUBLICACION",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TBL_PUBLICACION_IMAGENES_ID_PUBLICACION",
                table: "TBL_PUBLICACION_IMAGENES",
                column: "ID_PUBLICACION");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TBL_PUBLICACION_IMAGENES");

            migrationBuilder.DropTable(
                name: "TBL_PUBLICACIONES");
        }
    }
}
