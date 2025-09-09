using ITI_MVC.BLL.Interfaces;
using ITI_MVC.BLL.Services;
using ITI_MVC.DAL.Models;
using ITI_MVC.ViewModels.Courses;
using Microsoft.AspNetCore.Mvc;

namespace ITI_MVC.Controllers;
public class CoursesController(ICourseService courseService) : Controller
{
	public async Task<IActionResult> Index(string? category = null)
	{
		var courses = await courseService.GetAllAsync();

		if (category != null)
		{
			courses = courses.Where(c => c.Category.ToString().Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
		}

		ViewBag.SelectedCategory = category;

		return View(courses);
	}

	public async Task<IActionResult> GetById(Guid id)
	{
		var course = await courseService.GetDetailsAsync(id);
		if (course == null)
		{
			return NotFound();
		}
		return View("Details", course);
	}

	[AcceptVerbs("Get", "Post")]
	public async Task<IActionResult> IsCourseNameAvailable(string name, Guid id)
	{
		var exists = await courseService.IsNameUniqueAsync(name, id);

		return exists ? Json($"The course name '{name}' is already in use.") : Json(true);
	}

	[HttpGet]
	public async Task<IActionResult> Create()
	{
		var model = await courseService.GetCreateVMAsync();

		ViewBag.Categories = Enum.GetValues(typeof(Category));
		return View(model);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(CreateCourseVM course)
	{
		if (ModelState.IsValid)
		{
			course.Id = Guid.NewGuid();

			var ok = await courseService.CreateAsync(course);
			if (!ok)
			{
				ModelState.AddModelError(nameof(course.Name), "Course name already exists.");

				//course.Instructors = (await courseService.GetCreateVMAsync()).Instructors;

				return View(course);
			}

			TempData["SuccessMessage"] = "Course created successfully.";

			return RedirectToAction(nameof(Index));
		}
		return View(course);
	}

	[HttpGet]
	public async Task<IActionResult> Edit(Guid id)
	{
		ViewBag.Categories = Enum.GetValues(typeof(Category));

		var course = await courseService.GetEditVMAsync(id);
		if (course == null) return NotFound();

		return View(course);
	}
	
	[HttpPost]
	public async Task<IActionResult> Edit(Guid id, EditCourseVM vm)
	{
		if (id != vm.Id) return NotFound();

		if (!ModelState.IsValid)
		{
			var fresh = await courseService.GetEditVMAsync(id);
			vm.Instructors = fresh?.Instructors;
			return View(vm);
		}

		var ok = await courseService.UpdateAsync(id, vm);
		if (!ok)
		{
			ModelState.AddModelError(nameof(vm.Name), "Course name already exists or course not found.");
			var fresh = await courseService.GetEditVMAsync(id);
			vm.Instructors = fresh?.Instructors;
			return View(vm);
		}

		TempData["Success"] = "Course updated successfully.";
		return RedirectToAction(nameof(Index));
	}

	[HttpGet]
	public async Task<IActionResult> Delete(Guid id)
	{
		var course = await courseService.GetDetailsAsync(id);

		if (course == null)
		{
			return NotFound();
		}

		return View(course);
	}

	[HttpPost, ActionName("Delete")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> DeleteConfirmed(Guid id)
	{
		try
		{
			await courseService.DeleteAsync(id);
			TempData["SuccessMessage"] = "Course has been successfully deleted.";
			return RedirectToAction(nameof(Index));
		}
		catch
		{
			TempData["ErrorMessage"] = "An error occurred while deleting the course. Please try again.";
			return RedirectToAction(nameof(Index));
		}
	}

}
