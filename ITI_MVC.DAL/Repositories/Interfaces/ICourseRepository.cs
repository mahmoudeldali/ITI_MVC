using ITI_MVC.DAL.Models;

namespace ITI_MVC.Data.Repositories.Interfaces;

public interface ICourseRepository
{
	Task<IEnumerable<Course>> GetAllAsync();
	Task<Course?> GetByIdAsync(Guid id, bool includeInstructor = false);
	Task AddAsync(Course entity);
	void Update(Course entity);
	void Delete(Course entity);
	Task<bool> NameExistsAsync(string name, Guid? excludeId = null);
	Task<int> SaveAsync();
}