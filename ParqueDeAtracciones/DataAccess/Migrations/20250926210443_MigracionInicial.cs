using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class MigracionInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Atracciones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EdadMinima = table.Column<int>(type: "int", nullable: false),
                    CapacidadMaxima = table.Column<int>(type: "int", nullable: false),
                    AforoActual = table.Column<int>(type: "int", nullable: false),
                    CantidadIncidencias = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Atracciones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EventosTematicos",
                columns: table => new
                {
                    Nombre = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    FechaHora = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Aforo = table.Column<int>(type: "int", nullable: false),
                    CostoAdicional = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventosTematicos", x => x.Nombre);
                });

            migrationBuilder.CreateTable(
                name: "EventoTematicoAtraccion",
                columns: table => new
                {
                    AtraccionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventoTematicoNombre = table.Column<string>(type: "nvarchar(25)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventoTematicoAtraccion", x => new { x.AtraccionId, x.EventoTematicoNombre });
                    table.ForeignKey(
                        name: "FK_EventoTematicoAtraccion_Atracciones_AtraccionId",
                        column: x => x.AtraccionId,
                        principalTable: "Atracciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EventoTematicoAtraccion_EventosTematicos_EventoTematicoNombre",
                        column: x => x.EventoTematicoNombre,
                        principalTable: "EventosTematicos",
                        principalColumn: "Nombre",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EventoTematicoAtraccion_EventoTematicoNombre",
                table: "EventoTematicoAtraccion",
                column: "EventoTematicoNombre");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EventoTematicoAtraccion");

            migrationBuilder.DropTable(
                name: "Atracciones");

            migrationBuilder.DropTable(
                name: "EventosTematicos");
        }
    }
}
