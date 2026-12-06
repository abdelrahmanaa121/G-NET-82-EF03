using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace G_NET_82_EF03.Migrations
{
    /// <inheritdoc />
    public partial class intialmigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "categories",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ParentCategoryID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categories", x => x.ID);
                    table.ForeignKey(
                        name: "FK_categories_categories_ParentCategoryID",
                        column: x => x.ParentCategoryID,
                        principalTable: "categories",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "instructors",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Bio = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    JoinedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_instructors", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "students",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DOB = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_students", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "courses",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Decription = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Level = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PublishedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    InstructorID = table.Column<int>(type: "int", nullable: false),
                    CategoryID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_courses", x => x.ID);
                    table.ForeignKey(
                        name: "FK_courses_categories_CategoryID",
                        column: x => x.CategoryID,
                        principalTable: "categories",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_courses_instructors_InstructorID",
                        column: x => x.InstructorID,
                        principalTable: "instructors",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "enrollments",
                columns: table => new
                {
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    CourseID = table.Column<int>(type: "int", nullable: false),
                    EnrolledAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProgressPercentage = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FinalGarde = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_enrollments", x => new { x.StudentID, x.CourseID });
                    table.ForeignKey(
                        name: "FK_enrollments_courses_CourseID",
                        column: x => x.CourseID,
                        principalTable: "courses",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_enrollments_students_StudentID",
                        column: x => x.StudentID,
                        principalTable: "students",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "categories",
                columns: new[] { "ID", "Description", "Name", "ParentCategoryID" },
                values: new object[,]
                {
                    { 1, "All programming topics", "Programming", null },
                    { 4, null, "Design", null }
                });

            migrationBuilder.InsertData(
                table: "instructors",
                columns: new[] { "ID", "Bio", "Email", "FullName", "JoinedAt" },
                values: new object[,]
                {
                    { 1, "Senior .NET backend developer.", "ahmed.hassan@learn.com", "Ahmed Hassan", new DateTime(2023, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Software architect and trainer.", "sara.mostafa@learn.com", "Sara Mostafa", new DateTime(2023, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, null, "omar.khaled@learn.com", "Omar Khaled", new DateTime(2024, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "categories",
                columns: new[] { "ID", "Description", "Name", "ParentCategoryID" },
                values: new object[,]
                {
                    { 2, "Server-side development", "Backend", 1 },
                    { 5, "User interface and experience", "UI/UX", 4 }
                });

            migrationBuilder.InsertData(
                table: "courses",
                columns: new[] { "ID", "CategoryID", "Decription", "InstructorID", "IsPublished", "Level", "Price", "PublishedAt", "Title" },
                values: new object[] { 1, 1, "Learn C# from zero.", 1, true, "Beginner", 500m, new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "C# Fundamentals" });

            migrationBuilder.InsertData(
                table: "courses",
                columns: new[] { "ID", "CategoryID", "Decription", "InstructorID", "Level", "Price", "PublishedAt", "Title" },
                values: new object[] { 6, 4, null, 3, "Intermediate", 650m, null, "Figma for Developers" });

            migrationBuilder.InsertData(
                table: "categories",
                columns: new[] { "ID", "Description", "Name", "ParentCategoryID" },
                values: new object[] { 3, "ASP.NET Core and EF Core", "ASP.NET", 2 });

            migrationBuilder.InsertData(
                table: "courses",
                columns: new[] { "ID", "CategoryID", "Decription", "InstructorID", "Level", "Price", "PublishedAt", "Title" },
                values: new object[] { 4, 2, null, 2, "Advanced", 1500m, null, "Microservices with .NET" });

            migrationBuilder.InsertData(
                table: "courses",
                columns: new[] { "ID", "CategoryID", "Decription", "InstructorID", "IsPublished", "Level", "Price", "PublishedAt", "Title" },
                values: new object[,]
                {
                    { 5, 5, "Design thinking essentials.", 3, true, "Beginner", 400m, new DateTime(2024, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "UI/UX Basics" },
                    { 2, 3, "Build REST APIs.", 1, true, "Intermediate", 900m, new DateTime(2024, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "ASP.NET Core Web API" },
                    { 3, 3, "Mappings, migrations, performance.", 2, true, "Advanced", 1200m, new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "EF Core Deep Dive" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_categories_ParentCategoryID",
                table: "categories",
                column: "ParentCategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_courses_CategoryID",
                table: "courses",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_courses_InstructorID",
                table: "courses",
                column: "InstructorID");

            migrationBuilder.CreateIndex(
                name: "IX_enrollments_CourseID",
                table: "enrollments",
                column: "CourseID");

            migrationBuilder.CreateIndex(
                name: "IX_instructors_Email",
                table: "instructors",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_students_Email",
                table: "students",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "enrollments");

            migrationBuilder.DropTable(
                name: "courses");

            migrationBuilder.DropTable(
                name: "students");

            migrationBuilder.DropTable(
                name: "categories");

            migrationBuilder.DropTable(
                name: "instructors");
        }
    }
}
