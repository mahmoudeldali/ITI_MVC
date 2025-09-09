using System.ComponentModel.DataAnnotations;

namespace ITI_MVC.DAL.Models;
public class Instructor
{
	[Key] public Guid Id { get; set; }
	[Required, MaxLength(80)] public string FirstName { get; set; } = string.Empty;
	[Required, MaxLength(80)] public string LastName { get; set; } = string.Empty;
	[MaxLength(1000)] public string Bio { get; set; } = string.Empty;
	public Specialization Specialization { get; set; }
	public bool IsActive { get; set; }

	public ICollection<Course> Courses { get; set; } = new List<Course>();
}