using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Heladeria.WebApi.Migrations
{
    /// <inheritdoc />
    public partial class ActualizacionModeloHeladeria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RecetaIngredientes");

            migrationBuilder.DropTable(
                name: "Ingredientes");

            migrationBuilder.DropTable(
                name: "Recetas");

            migrationBuilder.DropColumn(
                name: "Descripcion",
                table: "Promociones");

            migrationBuilder.DropColumn(
                name: "Precio",
                table: "GustosHelados");

            migrationBuilder.RenameColumn(
                name: "Titulo",
                table: "Promociones",
                newName: "Nombre");

            migrationBuilder.RenameColumn(
                name: "nombre",
                table: "MetodosPago",
                newName: "Nombre");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Clientes",
                newName: "Apellido");

            migrationBuilder.AddColumn<bool>(
                name: "Activa",
                table: "Promociones",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "PorcentajeDescuento",
                table: "Promociones",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "Fecha",
                table: "Pedidos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "PromocionId",
                table: "Pedidos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EnvaseId",
                table: "DetallePedidos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Envases",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Envases", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Toppings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrecioExtra = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Toppings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EnvasesToppings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DetallePedidoId = table.Column<int>(type: "int", nullable: false),
                    ToppingId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnvasesToppings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnvasesToppings_DetallePedidos_DetallePedidoId",
                        column: x => x.DetallePedidoId,
                        principalTable: "DetallePedidos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EnvasesToppings_Toppings_ToppingId",
                        column: x => x.ToppingId,
                        principalTable: "Toppings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_PromocionId",
                table: "Pedidos",
                column: "PromocionId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallePedidos_EnvaseId",
                table: "DetallePedidos",
                column: "EnvaseId");

            migrationBuilder.CreateIndex(
                name: "IX_EnvasesToppings_DetallePedidoId",
                table: "EnvasesToppings",
                column: "DetallePedidoId");

            migrationBuilder.CreateIndex(
                name: "IX_EnvasesToppings_ToppingId",
                table: "EnvasesToppings",
                column: "ToppingId");

            migrationBuilder.AddForeignKey(
                name: "FK_DetallePedidos_Envases_EnvaseId",
                table: "DetallePedidos",
                column: "EnvaseId",
                principalTable: "Envases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Pedidos_Promociones_PromocionId",
                table: "Pedidos",
                column: "PromocionId",
                principalTable: "Promociones",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetallePedidos_Envases_EnvaseId",
                table: "DetallePedidos");

            migrationBuilder.DropForeignKey(
                name: "FK_Pedidos_Promociones_PromocionId",
                table: "Pedidos");

            migrationBuilder.DropTable(
                name: "Envases");

            migrationBuilder.DropTable(
                name: "EnvasesToppings");

            migrationBuilder.DropTable(
                name: "Toppings");

            migrationBuilder.DropIndex(
                name: "IX_Pedidos_PromocionId",
                table: "Pedidos");

            migrationBuilder.DropIndex(
                name: "IX_DetallePedidos_EnvaseId",
                table: "DetallePedidos");

            migrationBuilder.DropColumn(
                name: "Activa",
                table: "Promociones");

            migrationBuilder.DropColumn(
                name: "PorcentajeDescuento",
                table: "Promociones");

            migrationBuilder.DropColumn(
                name: "Fecha",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "PromocionId",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "EnvaseId",
                table: "DetallePedidos");

            migrationBuilder.RenameColumn(
                name: "Nombre",
                table: "Promociones",
                newName: "Titulo");

            migrationBuilder.RenameColumn(
                name: "Nombre",
                table: "MetodosPago",
                newName: "nombre");

            migrationBuilder.RenameColumn(
                name: "Apellido",
                table: "Clientes",
                newName: "Email");

            migrationBuilder.AddColumn<string>(
                name: "Descripcion",
                table: "Promociones",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Precio",
                table: "GustosHelados",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "Ingredientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CostoUnidad = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ingredientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Recetas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GustoHeladoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recetas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Recetas_GustosHelados_GustoHeladoId",
                        column: x => x.GustoHeladoId,
                        principalTable: "GustosHelados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RecetaIngredientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IngredienteId = table.Column<int>(type: "int", nullable: false),
                    RecetaId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecetaIngredientes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecetaIngredientes_Ingredientes_IngredienteId",
                        column: x => x.IngredienteId,
                        principalTable: "Ingredientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RecetaIngredientes_Recetas_RecetaId",
                        column: x => x.RecetaId,
                        principalTable: "Recetas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RecetaIngredientes_IngredienteId",
                table: "RecetaIngredientes",
                column: "IngredienteId");

            migrationBuilder.CreateIndex(
                name: "IX_RecetaIngredientes_RecetaId",
                table: "RecetaIngredientes",
                column: "RecetaId");

            migrationBuilder.CreateIndex(
                name: "IX_Recetas_GustoHeladoId",
                table: "Recetas",
                column: "GustoHeladoId");
        }
    }
}
