using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobBoard.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddJobVacanciesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobVacancies_users_userId",
                table: "JobVacancies");

            migrationBuilder.AlterColumn<float>(
                name: "Salary",
                table: "JobVacancies",
                type: "REAL",
                nullable: true,
                oldClrType: typeof(float),
                oldType: "REAL");

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpiresAt",
                table: "JobVacancies",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "JobVacancies",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancies_users_userId",
                table: "JobVacancies",
                column: "userId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobVacancies_users_userId",
                table: "JobVacancies");

            migrationBuilder.DropColumn(
                name: "ExpiresAt",
                table: "JobVacancies");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "JobVacancies");

            migrationBuilder.AlterColumn<float>(
                name: "Salary",
                table: "JobVacancies",
                type: "REAL",
                nullable: false,
                defaultValue: 0f,
                oldClrType: typeof(float),
                oldType: "REAL",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_JobVacancies_users_userId",
                table: "JobVacancies",
                column: "userId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
