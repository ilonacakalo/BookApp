using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookApp.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddReadingListItemProgress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProgressPercent",
                table: "ReadingListBooks",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProgressPercent",
                table: "ReadingListBooks");
        }
    }
}
