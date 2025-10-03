using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hall_Schedule.Migrations
{
    /// <inheritdoc />
    public partial class asss22 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Student_count",
                table: "Table",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Student_count",
                table: "Table");
        }
    }
}
