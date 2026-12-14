using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PolestarArenden.Infrastructure.Migrations.Postgres
{
    /// <inheritdoc />
    public partial class AddCarStaysAtWorkshop : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CarStaysAtWorkshop",
                table: "ClaimCases",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CarStaysAtWorkshop",
                table: "ClaimCases");
        }
    }
}
