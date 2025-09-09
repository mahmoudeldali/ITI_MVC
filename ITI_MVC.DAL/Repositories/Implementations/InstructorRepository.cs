using ITI_MVC.DAL.Models;
using ITI_MVC.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ITI_MVC.Data.Repositories.Implementations;
public class InstructorRepository(StoreDbContext _ctx) : IInstructorRepository
{
	public async Task<IEnumerable<Instructor>> GetAllActiveAsync() => await _ctx.Instructors.AsNoTracking().Where(i => i.IsActive).ToListAsync();

	public Task<Instructor?> GetByIdAsync(Guid id) => _ctx.Instructors.AsNoTracking().FirstOrDefaultAsync(i => i.Id == id);
}