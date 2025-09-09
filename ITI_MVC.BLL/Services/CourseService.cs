using ITI_MVC.BLL.Interfaces;
using ITI_MVC.DAL.Models;
using ITI_MVC.Data.Repositories.Interfaces;
using ITI_MVC.ViewModels.Courses;

namespace ITI_MVC.BLL.Services;
public class CourseService(ICourseRepository c, IInstructorRepository i) : ICourseService
{
	public async Task<IEnumerable<CourseDetailsVM>> GetAllAsync()
	{
		var items = await c.GetAllAsync();
		return items.Select(MapToDetailsVM);
	}

	public async Task<CourseDetailsVM> GetDetailsAsync(Guid id)
	{
		var entity = await c.GetByIdAsync(id, includeInstructor: true);
		return entity is null ? null : MapToDetailsVM(entity);
	}

	public async Task<CreateCourseVM> GetCreateVMAsync()
		=> new CreateCourseVM { Instructors = await BuildInstructors() };

	public async Task<EditCourseVM> GetEditVMAsync(Guid id)
	{
		var entity = await c.GetByIdAsync(id);
		if (entity == null) return null;

		return new EditCourseVM
		{
			Id = entity.Id,
			Name = entity.Name,
			Description = entity.Description,
			Category = entity.Category,
			StartDate = entity.StartDate,
			EndDate = entity.EndDate,
			IsActive = entity.IsActive,
			InstructorId = entity.InstructorId,
			Instructors = await BuildInstructors()
		};
	}

	public async Task<bool> CreateAsync(CreateCourseVM vm)
	{
		if (await c.NameExistsAsync(vm.Name)) return false;

		var entity = new Course
		{
			Id = Guid.NewGuid(),
			Name = vm.Name,
			Description = vm.Description,
			Category = vm.Category,
			StartDate = vm.StartDate,
			EndDate = vm.EndDate,
			IsActive = vm.IsActive,
			InstructorId = vm.InstructorId
		};
		await c.AddAsync(entity);
		await c.SaveAsync();
		return true;
	}

	public async Task<bool> UpdateAsync(Guid id, EditCourseVM vm)
	{
		var entity = await c.GetByIdAsync(id);
		if (entity == null) return false;

		if (await c.NameExistsAsync(vm.Name, excludeId: id)) return false;

		entity.Name = vm.Name;
		entity.Description = vm.Description;
		entity.Category = vm.Category;
		entity.StartDate = vm.StartDate;
		entity.EndDate = vm.EndDate;
		entity.IsActive = vm.IsActive;
		entity.InstructorId = vm.InstructorId;

		c.Update(entity);
		await c.SaveAsync();
		return true;
	}

	public async Task<bool> DeleteAsync(Guid id)
	{
		var entity = await c.GetByIdAsync(id);
		if (entity == null) return false;

		c.Delete(entity);
		await c.SaveAsync();
		return true;
	}

	public Task<bool> IsNameUniqueAsync(string name, Guid? excludeId = null)
		=> c.NameExistsAsync(name, excludeId).ContinueWith(t => !t.Result);

	private async Task<IEnumerable<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>> BuildInstructors()
	{
		var all = await i.GetAllActiveAsync();
		return all.Select(i => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
		{
			Value = i.Id.ToString(),
			Text = $"{i.FirstName} {i.LastName}"
		});
	}

	private static CourseDetailsVM MapToDetailsVM(Course c) => new CourseDetailsVM
	{
		Id = c.Id,
		Name = c.Name,
		Description = c.Description,
		Category = c.Category,
		StartDate = c.StartDate,
		EndDate = c.EndDate,
		IsActive = c.IsActive,
		InstructorFullName = c.Instructor != null
			? $"{c.Instructor.FirstName} {c.Instructor.LastName}"
			: null,
		InstructorId = c.InstructorId
	};
}