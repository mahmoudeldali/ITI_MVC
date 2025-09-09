using ITI_MVC.ViewModels.Courses;

namespace ITI_MVC.BLL.Interfaces;
public interface ICourseService
{
	Task<IEnumerable<CourseDetailsVM>> GetAllAsync();
	Task<CourseDetailsVM> GetDetailsAsync(Guid id);
	Task<CreateCourseVM> GetCreateVMAsync();
	Task<EditCourseVM> GetEditVMAsync(Guid id);
	Task<bool> CreateAsync(CreateCourseVM vm);
	Task<bool> UpdateAsync(Guid id, EditCourseVM vm);
	Task<bool> DeleteAsync(Guid id);
	Task<bool> IsNameUniqueAsync(string name, Guid? excludeId = null);
}