using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ITI_MVC.DAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class a1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Instructors",
                columns: new[] { "Id", "Bio", "FirstName", "IsActive", "LastName", "Specialization" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "Senior instructor in programming and software engineering.", "Ali", true, "Nasr", 0 },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "Experienced data scientist with a passion for AI and machine learning.", "Sara", true, "Hassan", 2 },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "Web development instructor specializing in ASP.NET Core and Angular.", "Mohamed", false, "Omar", 0 },
                    { new Guid("44444444-4444-4444-4444-444444444444"), "Cybersecurity expert and lecturer with 10 years of experience.", "Mona", true, "Adel", 0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));

            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"));

            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"));
        }
    }
}
