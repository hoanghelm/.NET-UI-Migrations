using eCommmerce.BusinessLogics.Common;
using eCommmerce.BusinessLogics.DTOs;

namespace eCommmerce.BusinessLogics.Validators;

public class UpdateProductValidator : IValidator<UpdateProductDto>
{
    public ServiceResult Validate(UpdateProductDto model)
    {
        var errors = new List<string>();

        if (model.Id == Guid.Empty)
            errors.Add("Product ID is required.");

        if (string.IsNullOrWhiteSpace(model.Name))
            errors.Add("Product name is required.");
        else if (model.Name.Length > 200)
            errors.Add("Product name cannot exceed 200 characters.");

        if (string.IsNullOrWhiteSpace(model.SKU))
            errors.Add("SKU is required.");
        else if (model.SKU.Length > 50)
            errors.Add("SKU cannot exceed 50 characters.");

        if (model.Price < 0)
            errors.Add("Price cannot be negative.");

        if (model.StockQuantity < 0)
            errors.Add("Stock quantity cannot be negative.");

        if (model.Description?.Length > 2000)
            errors.Add("Description cannot exceed 2000 characters.");

        if (model.Category?.Length > 100)
            errors.Add("Category cannot exceed 100 characters.");

        return errors.Any()
            ? ServiceResult.Failure(errors)
            : ServiceResult.Success();
    }
}
