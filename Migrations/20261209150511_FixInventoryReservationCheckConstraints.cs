using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgroManager.Migrations
{
    /// <inheritdoc />
    public partial class FixInventoryReservationCheckConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Reserva_CantidadesDentroDelLimite",
                table: "ReservasInventario");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Reserva_CantidadesNoNegativas",
                table: "ReservasInventario");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Reserva_CantidadReservada",
                table: "ReservasInventario");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Reserva_CantidadesDentroDelLimite",
                table: "ReservasInventario",
                sql: "CAST(CantidadDespachada AS NUMERIC) + CAST(CantidadLiberada AS NUMERIC) <= CAST(CantidadReservada AS NUMERIC)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Reserva_CantidadesNoNegativas",
                table: "ReservasInventario",
                sql: "CAST(CantidadDespachada AS NUMERIC) >= 0 AND CAST(CantidadLiberada AS NUMERIC) >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Reserva_CantidadReservada",
                table: "ReservasInventario",
                sql: "CAST(CantidadReservada AS NUMERIC) > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Reserva_CantidadesDentroDelLimite",
                table: "ReservasInventario");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Reserva_CantidadesNoNegativas",
                table: "ReservasInventario");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Reserva_CantidadReservada",
                table: "ReservasInventario");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Reserva_CantidadesDentroDelLimite",
                table: "ReservasInventario",
                sql: "CantidadDespachada + CantidadLiberada <= CantidadReservada");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Reserva_CantidadesNoNegativas",
                table: "ReservasInventario",
                sql: "CantidadDespachada >= 0 AND CantidadLiberada >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Reserva_CantidadReservada",
                table: "ReservasInventario",
                sql: "CantidadReservada > 0");
        }
    }
}
