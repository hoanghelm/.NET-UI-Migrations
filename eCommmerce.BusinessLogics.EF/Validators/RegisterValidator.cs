using System.Text.RegularExpressions;
using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.BusinessLogics.EF.DTOs.Users;

namespace eCommmerce.BusinessLogics.EF.Validators;

public class RegisterValidator : IValidator<RegisterDto>
{
    public ServiceResult Validate(RegisterDto model)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(model.Username))
            errors.Add("Username is required.");

        if (string.IsNullOrWhiteSpace(model.Email))
            errors.Add("Email is required.");
        else if (!Regex.IsMatch(model.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            errors.Add("Email is not valid.");

        if (string.IsNullOrWhiteSpace(model.Password))
            errors.Add("Password is required.");
        else if (model.Password.Length < 6)
            errors.Add("Password must be at least 6 characters.");

        if (model.Password != model.ConfirmPassword)
            errors.Add("Password and Confirm Password do not match.");

        if (string.IsNullOrWhiteSpace(model.FullName))
            errors.Add("Full name is required.");

        return errors.Count > 0 ? ServiceResult.Failure(errors) : ServiceResult.Success();
    }
}
