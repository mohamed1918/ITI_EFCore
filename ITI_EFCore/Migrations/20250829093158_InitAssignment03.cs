using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ITI_EFCore.Migrations
{
    /// <inheritdoc />
    public partial class InitAssignment03 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Ins_ID",
                table: "Departments");

            migrationBuilder.RenameColumn(
                name: "Dep_Id",
                table: "Students",
                newName: "Dept_ID");

            migrationBuilder.RenameColumn(
                name: "Adress",
                table: "Instructors",
                newName: "Address");

            migrationBuilder.RenameColumn(
                name: "Top_ID",
                table: "Courses",
                newName: "Topic_ID");

            migrationBuilder.AlterColumn<string>(
                name: "LName",
                table: "Students",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "FName",
                table: "Students",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "HiringDate",
                table: "Departments",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "date");

            migrationBuilder.AddColumn<int>(
                name: "Manager_ID",
                table: "Departments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_Dept_ID",
                table: "Students",
                column: "Dept_ID");

            migrationBuilder.CreateIndex(
                name: "IX_StudCourses_Course_ID",
                table: "StudCourses",
                column: "Course_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Instructors_Dept_ID",
                table: "Instructors",
                column: "Dept_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Departments_Manager_ID",
                table: "Departments",
                column: "Manager_ID",
                unique: true,
                filter: "[Manager_ID] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_Topic_ID",
                table: "Courses",
                column: "Topic_ID");

            migrationBuilder.CreateIndex(
                name: "IX_CourseInsts_Course_ID",
                table: "CourseInsts",
                column: "Course_ID");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseInsts_Courses_Course_ID",
                table: "CourseInsts",
                column: "Course_ID",
                principalTable: "Courses",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseInsts_Instructors_inst_ID",
                table: "CourseInsts",
                column: "inst_ID",
                principalTable: "Instructors",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Topics_Topic_ID",
                table: "Courses",
                column: "Topic_ID",
                principalTable: "Topics",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_Instructors_Manager_ID",
                table: "Departments",
                column: "Manager_ID",
                principalTable: "Instructors",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Instructors_Departments_Dept_ID",
                table: "Instructors",
                column: "Dept_ID",
                principalTable: "Departments",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudCourses_Courses_Course_ID",
                table: "StudCourses",
                column: "Course_ID",
                principalTable: "Courses",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudCourses_Students_stud_ID",
                table: "StudCourses",
                column: "stud_ID",
                principalTable: "Students",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Departments_Dept_ID",
                table: "Students",
                column: "Dept_ID",
                principalTable: "Departments",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseInsts_Courses_Course_ID",
                table: "CourseInsts");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseInsts_Instructors_inst_ID",
                table: "CourseInsts");

            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Topics_Topic_ID",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_Departments_Instructors_Manager_ID",
                table: "Departments");

            migrationBuilder.DropForeignKey(
                name: "FK_Instructors_Departments_Dept_ID",
                table: "Instructors");

            migrationBuilder.DropForeignKey(
                name: "FK_StudCourses_Courses_Course_ID",
                table: "StudCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_StudCourses_Students_stud_ID",
                table: "StudCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_Departments_Dept_ID",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_Dept_ID",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_StudCourses_Course_ID",
                table: "StudCourses");

            migrationBuilder.DropIndex(
                name: "IX_Instructors_Dept_ID",
                table: "Instructors");

            migrationBuilder.DropIndex(
                name: "IX_Departments_Manager_ID",
                table: "Departments");

            migrationBuilder.DropIndex(
                name: "IX_Courses_Topic_ID",
                table: "Courses");

            migrationBuilder.DropIndex(
                name: "IX_CourseInsts_Course_ID",
                table: "CourseInsts");

            migrationBuilder.DropColumn(
                name: "Manager_ID",
                table: "Departments");

            migrationBuilder.RenameColumn(
                name: "Dept_ID",
                table: "Students",
                newName: "Dep_Id");

            migrationBuilder.RenameColumn(
                name: "Address",
                table: "Instructors",
                newName: "Adress");

            migrationBuilder.RenameColumn(
                name: "Topic_ID",
                table: "Courses",
                newName: "Top_ID");

            migrationBuilder.AlterColumn<string>(
                name: "LName",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "FName",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<DateTime>(
                name: "HiringDate",
                table: "Departments",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<int>(
                name: "Ins_ID",
                table: "Departments",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
