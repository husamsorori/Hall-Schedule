using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hall_Schedule.Migrations
{
    /// <inheritdoc />
    public partial class saaa123 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Table_Courses_CourseId",
                table: "Table");

            migrationBuilder.DropIndex(
                name: "IX_Table_CourseId",
                table: "Table");

            migrationBuilder.DropColumn(
                name: "CourseId",
                table: "Table");

            migrationBuilder.DropColumn(
                name: "WeekDays",
                table: "Table");

            migrationBuilder.AlterColumn<string>(
                name: "Year",
                table: "Table",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Year",
                table: "Table",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CourseId",
                table: "Table",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WeekDays",
                table: "Table",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Table_CourseId",
                table: "Table",
                column: "CourseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Table_Courses_CourseId",
                table: "Table",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id");
        }
    }
}
