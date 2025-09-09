using ITI_MVC.DAL.Models;

namespace ITI_MVC.ViewModels.Courses;
public class CourseDetailsVM
{
	public Guid Id { get; set; }
	public string Name { get; set; }
	public string Description { get; set; }
	public Category Category { get; set; }
	public DateTime StartDate { get; set; }
	public DateTime EndDate { get; set; }
	public bool IsActive { get; set; }

	public Guid InstructorId { get; set; }
	public string InstructorFullName { get; set; }
}