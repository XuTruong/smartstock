using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddLocationToSerial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LocationID",
                table: "Serials",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Serials_LocationID",
                table: "Serials",
                column: "LocationID");

            migrationBuilder.AddForeignKey(
                name: "FK_Serials_StorageLocations_LocationID",
                table: "Serials",
                column: "LocationID",
                principalTable: "StorageLocations",
                principalColumn: "LocationID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Serials_StorageLocations_LocationID",
                table: "Serials");

            migrationBuilder.DropIndex(
                name: "IX_Serials_LocationID",
                table: "Serials");

            migrationBuilder.DropColumn(
                name: "LocationID",
                table: "Serials");
        }
    }
}
