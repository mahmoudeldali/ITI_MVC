using ITI_MVC.DAL.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ITI_MVC.ViewModels.Courses;
public class BaseCourseVM
{
	[Required, MaxLength(100)] public string Name { get; set; }
	[Required, MaxLength(500)] public string Description { get; set; }
	[Required] public Category Category { get; set; }

	[Required, DataType(DataType.Date)] public DateTime StartDate { get; set; }
	[Required, DataType(DataType.Date)] public DateTime EndDate { get; set; }

	public bool IsActive { get; set; }
	[Required] public Guid InstructorId { get; set; }

	// لعرض الـ dropdown – ViewModels فقط
	public IEnumerable<SelectListItem> Instructors { get; set; } = new List<SelectListItem>();
}