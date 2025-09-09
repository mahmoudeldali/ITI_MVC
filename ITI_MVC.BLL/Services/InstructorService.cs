using ITI_MVC.BLL.Interfaces;
using ITI_MVC.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ITI_MVC.BLL.Services;
public class InstructorService(IInstructorRepository repo) : IInstructorService
{
	public async Task<IEnumerable<SelectListItem>> GetActiveSelectListAsync()
	{
		var data = await repo.GetAllActiveAsync();
		return data.Select(i => new SelectListItem
		{
			Value = i.Id.ToString(),
			Text = $"{i.FirstName} {i.LastName}"
		});
	}
}