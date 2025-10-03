using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hall_Schedule.Migrations
{
    /// <inheritdoc />
    public partial class ssdsd1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Year",
                table: "Table",
                newName: "WeekDays");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "WeekDays",
                table: "Table",
                newName: "Year");
        }
    }
}
