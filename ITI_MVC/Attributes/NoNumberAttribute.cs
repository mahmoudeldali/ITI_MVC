using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ITI_MVC.Attributes;
public class NoNumberAttribute : ValidationAttribute
{
	protected override ValidationResult IsValid(object value, ValidationContext validationContext)
	{
		if (value is string stringValue)
		{
			if (Regex.IsMatch(stringValue, @"\d"))
			{
				return new ValidationResult("The course name cannot contain numbers.");
			}
		}
		return ValidationResult.Success;
	}
}