using ITI_MVC.DAL.Models;

namespace ITI_MVC.Data.Repositories.Interfaces;

public interface IInstructorRepository
{
	Task<IEnumerable<Instructor>> GetAllActiveAsync();
	Task<Instructor?> GetByIdAsync(Guid id);
}