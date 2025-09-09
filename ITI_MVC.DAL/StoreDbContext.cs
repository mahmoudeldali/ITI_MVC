using ITI_MVC.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace ITI_MVC.Data;
public class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options)
{
	public DbSet<Course> Courses { get; set; }
	public DbSet<Instructor> Instructors { get; set; }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);

        
        mb.Entity<Instructor>()
            .HasMany(i => i.Courses)
            .WithOne(c => c.Instructor)
            .HasForeignKey(c => c.InstructorId)
            .OnDelete(DeleteBehavior.Restrict);

        
        var instructor1Id = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var instructor2Id = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var instructor3Id = Guid.Parse("33333333-3333-3333-3333-333333333333");
        var instructor4Id = Guid.Parse("44444444-4444-4444-4444-444444444444");

        
        mb.Entity<Instructor>().HasData(
            new Instructor
            {
                Id = instructor1Id,
                FirstName = "Ali",
                LastName = "Nasr",
                Bio = "Senior instructor in programming and software engineering.",
                Specialization = Specialization.SoftwareDevelopment,
                IsActive = true
            },
            new Instructor
            {
                Id = instructor2Id,
                FirstName = "Sara",
                LastName = "Hassan",
                Bio = "Experienced data scientist with a passion for AI and machine learning.",
                Specialization = Specialization.Business,
                IsActive = true
            },
            new Instructor
            {
                Id = instructor3Id,
                FirstName = "Mohamed",
                LastName = "Omar",
                Bio = "Web development instructor specializing in ASP.NET Core and Angular.",
                Specialization = Specialization.SoftwareDevelopment,
                IsActive = false
            },
            new Instructor
            {
                Id = instructor4Id,
                FirstName = "Mona",
                LastName = "Adel",
                Bio = "Cybersecurity expert and lecturer with 10 years of experience.",
                Specialization = Specialization.SoftwareDevelopment,
                IsActive = true
            }
        );

        var course1Id = Guid.Parse("aaaa1111-1111-1111-1111-111111111111");
        var course2Id = Guid.Parse("aaaa2222-2222-2222-2222-222222222222");
        var course3Id = Guid.Parse("aaaa3333-3333-3333-3333-333333333333");
        var course4Id = Guid.Parse("aaaa4444-4444-4444-4444-444444444444");

        // Seed Data للكورسات
        mb.Entity<Course>().HasData(
            new Course
            {
                Id = course1Id,
                Name = "C# Fundamentals",
                Description = "Learn the basics of C# programming language.",
                Category = Category.Programming,
                StartDate = new DateTime(2025, 1, 10),
                EndDate = new DateTime(2025, 2, 10),
                IsActive = true,
                InstructorId = instructor1Id
            },
            new Course
            {
                Id = course2Id,
                Name = "Business Analysis Essentials",
                Description = "Introduction to business analysis and process modeling.",
                Category = Category.DataScience,
                StartDate = new DateTime(2025, 3, 1),
                EndDate = new DateTime(2025, 4, 1),
                IsActive = true,
                InstructorId = instructor2Id
            },
            new Course
            {
                Id = course3Id,
                Name = "ASP.NET Core Web Development",
                Description = "Build modern web apps using ASP.NET Core MVC.",
                Category = Category.Programming,
                StartDate = new DateTime(2025, 5, 15),
                EndDate = new DateTime(2025, 6, 15),
                IsActive = false,
                InstructorId = instructor3Id
            },
            new Course
            {
                Id = course4Id,
                Name = "Cybersecurity Basics",
                Description = "Introduction to cybersecurity concepts and practices.",
                Category = Category.Programming,
                StartDate = new DateTime(2025, 7, 1),
                EndDate = new DateTime(2025, 8, 1),
                IsActive = true,
                InstructorId = instructor4Id
            }
        );


    }

}