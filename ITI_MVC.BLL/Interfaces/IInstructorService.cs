using Microsoft.AspNetCore.Mvc.Rendering;

namespace ITI_MVC.BLL.Interfaces;

public interface IInstructorService
{
	Task<IEnumerable<SelectListItem>> GetActiveSelectListAsync();
}