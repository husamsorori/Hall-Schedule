using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hall_Schedule.Migrations
{
    /// <inheritdoc />
    public partial class sd22 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Table_Courses_CourseId",
                table: "Table");

            migrationBuilder.DropForeignKey(
                name: "FK_Table_Groups_GroupId",
                table: "Table");

            migrationBuilder.AlterColumn<int>(
                name: "GroupId",
                table: "Table",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "CourseId",
                table: "Table",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Table_Courses_CourseId",
                table: "Table",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Table_Groups_GroupId",
                table: "Table",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Table_Courses_CourseId",
                table: "Table");

            migrationBuilder.DropForeignKey(
                name: "FK_Table_Groups_GroupId",
                table: "Table");

            migrationBuilder.AlterColumn<int>(
                name: "GroupId",
                table: "Table",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CourseId",
                table: "Table",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Table_Courses_CourseId",
                table: "Table",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Table_Groups_GroupId",
                table: "Table",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
