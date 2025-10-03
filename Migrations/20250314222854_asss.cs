using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hall_Schedule.Migrations
{
    /// <inheritdoc />
    public partial class asss : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Type_table",
                table: "Table",
                newName: "Level");

            migrationBuilder.AddColumn<string>(
                name: "FacultyMemberIds",
                table: "Table",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FacultyMemberIds",
                table: "Table");

            migrationBuilder.RenameColumn(
                name: "Level",
                table: "Table",
                newName: "Type_table");
        }
    }
}
