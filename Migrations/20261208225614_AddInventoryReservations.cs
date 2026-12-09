using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgroManager.Migrations
{
    /// <inheritdoc />
    public partial class AddInventoryReservations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VersionReservas",
                table: "LotePallets",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ReservasInventario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PedidoDetalleId = table.Column<int>(type: "INTEGER", nullable: false),
                    LotePalletId = table.Column<int>(type: "INTEGER", nullable: false),
                    CantidadReservada = table.Column<decimal>(type: "TEXT", nullable: false),
                    CantidadDespachada = table.Column<decimal>(type: "TEXT", nullable: false),
                    CantidadLiberada = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservasInventario", x => x.Id);
                    table.CheckConstraint("CK_Reserva_CantidadesDentroDelLimite", "CantidadDespachada + CantidadLiberada <= CantidadReservada");
                    table.CheckConstraint("CK_Reserva_CantidadesNoNegativas", "CantidadDespachada >= 0 AND CantidadLiberada >= 0");
                    table.CheckConstraint("CK_Reserva_CantidadReservada", "CantidadReservada > 0");
                    table.ForeignKey(
                        name: "FK_ReservasInventario_LotePallets_LotePalletId",
                        column: x => x.LotePalletId,
                        principalTable: "LotePallets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReservasInventario_PedidoDetalles_PedidoDetalleId",
                        column: x => x.PedidoDetalleId,
                        principalTable: "PedidoDetalles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MovimientosReservaInventario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ReservaInventarioId = table.Column<int>(type: "INTEGER", nullable: false),
                    TipoMovimiento = table.Column<int>(type: "INTEGER", nullable: false),
                    Cantidad = table.Column<decimal>(type: "TEXT", nullable: false),
                    Fecha = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    Motivo = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimientosReservaInventario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MovimientosReservaInventario_ReservasInventario_ReservaInventarioId",
                        column: x => x.ReservaInventarioId,
                        principalTable: "ReservasInventario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovimientosReservaInventario_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosReservaInventario_ReservaInventarioId",
                table: "MovimientosReservaInventario",
                column: "ReservaInventarioId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosReservaInventario_UserId",
                table: "MovimientosReservaInventario",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ReservasInventario_LotePalletId",
                table: "ReservasInventario",
                column: "LotePalletId");

            migrationBuilder.CreateIndex(
                name: "IX_ReservasInventario_PedidoDetalleId",
                table: "ReservasInventario",
                column: "PedidoDetalleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MovimientosReservaInventario");

            migrationBuilder.DropTable(
                name: "ReservasInventario");

            migrationBuilder.DropColumn(
                name: "VersionReservas",
                table: "LotePallets");
        }
    }
}
