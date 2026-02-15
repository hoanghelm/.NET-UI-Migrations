using eCommmerce.BusinessLogics.EF.Common;

namespace eCommmerce.BusinessLogics.EF.Validators;

public interface IValidator<T>
{
    ServiceResult Validate(T model);
}
