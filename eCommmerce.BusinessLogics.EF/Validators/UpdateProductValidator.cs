using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.BusinessLogics.EF.DTOs.Products;

namespace eCommmerce.BusinessLogics.EF.Validators;

public class UpdateProductValidator : IValidator<UpdateProductDto>
{
    public ServiceResult Validate(UpdateProductDto model)
    {
        var errors = new List<string>();

        if (model.Id == Guid.Empty)
            errors.Add("Id is required.");

        if (string.IsNullOrWhiteSpace(model.Name))
            errors.Add("Name is required.");
        else if (model.Name.Length > 200)
            errors.Add("Name must not exceed 200 characters.");

        if (string.IsNullOrWhiteSpace(model.SKU))
            errors.Add("SKU is required.");
        else if (model.SKU.Length > 50)
            errors.Add("SKU must not exceed 50 characters.");

        if (model.Price < 0)
            errors.Add("Price must be greater than or equal to 0.");

        if (model.StockQuantity < 0)
            errors.Add("Stock quantity must be greater than or equal to 0.");

        if (model.Description != null && model.Description.Length > 2000)
            errors.Add("Description must not exceed 2000 characters.");

        return errors.Count > 0 ? ServiceResult.Failure(errors) : ServiceResult.Success();
    }
}
