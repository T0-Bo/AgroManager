using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgroManager.Migrations
{
    /// <inheritdoc />
    public partial class AddPedidoDetalleVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Version",
                table: "PedidoDetalles",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Version",
                table: "PedidoDetalles");
        }
    }
}
