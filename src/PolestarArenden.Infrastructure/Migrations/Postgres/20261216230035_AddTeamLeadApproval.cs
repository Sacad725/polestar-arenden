using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PolestarArenden.Infrastructure.Migrations.Postgres
{
    /// <inheritdoc />
    public partial class AddTeamLeadApproval : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedByTeamLeadAt",
                table: "Decisions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedByTeamLeadId",
                table: "Decisions",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Decisions_ApprovedByTeamLeadId",
                table: "Decisions",
                column: "ApprovedByTeamLeadId");

            migrationBuilder.AddForeignKey(
                name: "FK_Decisions_Users_ApprovedByTeamLeadId",
                table: "Decisions",
                column: "ApprovedByTeamLeadId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Decisions_Users_ApprovedByTeamLeadId",
                table: "Decisions");

            migrationBuilder.DropIndex(
                name: "IX_Decisions_ApprovedByTeamLeadId",
                table: "Decisions");

            migrationBuilder.DropColumn(
                name: "ApprovedByTeamLeadAt",
                table: "Decisions");

            migrationBuilder.DropColumn(
                name: "ApprovedByTeamLeadId",
                table: "Decisions");
        }
    }
}
