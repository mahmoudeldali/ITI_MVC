using ITI_MVC.DAL.Models;
using ITI_MVC.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ITI_MVC.Data.Repositories.Implementations;
public class CourseRepository(StoreDbContext _ctx) : ICourseRepository
{
	public async Task<IEnumerable<Course>> GetAllAsync() => await _ctx.Courses.Include(c => c.Instructor).AsNoTracking().ToListAsync();

	public async Task<Course?> GetByIdAsync(Guid id, bool includeInstructor = false)
	{
		var set = _ctx.Courses.AsQueryable();

		if (includeInstructor) set = set.Include(c => c.Instructor);

		return await set.FirstOrDefaultAsync(c => c.Id == id);
	}

	public async Task AddAsync(Course entity) => await _ctx.Courses.AddAsync(entity);

	public void Update(Course entity) => _ctx.Courses.Update(entity);

	public void Delete(Course entity) => _ctx.Courses.Remove(entity);

	public async Task<bool> NameExistsAsync(string name, Guid? excludeId = null)
		=> await _ctx.Courses.AnyAsync(c => c.Name == name && (!excludeId.HasValue || c.Id != excludeId.Value));

	public Task<int> SaveAsync() => _ctx.SaveChangesAsync();
}
