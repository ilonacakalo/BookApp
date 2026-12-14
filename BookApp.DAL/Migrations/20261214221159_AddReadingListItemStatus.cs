using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookApp.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddReadingListItemStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AddedAt",
                table: "ReadingListBooks",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<DateTime>(
                name: "FinishedAt",
                table: "ReadingListBooks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartedAt",
                table: "ReadingListBooks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "ReadingListBooks",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AddedAt",
                table: "ReadingListBooks");

            migrationBuilder.DropColumn(
                name: "FinishedAt",
                table: "ReadingListBooks");

            migrationBuilder.DropColumn(
                name: "StartedAt",
                table: "ReadingListBooks");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "ReadingListBooks");
        }
    }
}
