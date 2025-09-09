//using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
//using ITI_MVC.Attributes;

namespace ITI_MVC.DAL.Models;
//public class Course
//{
//	[Key] public Guid Id { get; set; }

//	[Required] 
//	[MaxLength(100)]
//	[Remote(action: "IsCourseNameAvailable", controller: "Courses", AdditionalFields = nameof(Id))]
//	[NoNumber(ErrorMessage = "Course name must not contain numbers.")]
//	public string Name { get; set; } = string.Empty;

//	[Required] [MaxLength(500)] public string Description { get; set; } = string.Empty;
//	[Required] public Category Category { get; set; }
//	[Required] public DateTime StartDate { get; set; }
//	[Required] public DateTime EndDate { get; set; }
//	public bool IsActive { get; set; }
//}

public class Course
{
	[Key] public Guid Id { get; set; }

	[Required, MaxLength(100)] public string Name { get; set; }
	[Required, MaxLength(500)] public string Description { get; set; }
	[Required] public Category Category { get; set; }

	[Required, DataType(DataType.Date)] public DateTime StartDate { get; set; }
	[Required, DataType(DataType.Date)] public DateTime EndDate { get; set; }

	public bool IsActive { get; set; }

	[Required] public Guid InstructorId { get; set; }
	public Instructor Instructor { get; set; }
}