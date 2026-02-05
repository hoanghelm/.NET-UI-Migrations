using eCommmerce.BusinessLogics.Common;

namespace eCommmerce.BusinessLogics.Validators;

public interface IValidator<T>
{
    ServiceResult Validate(T model);
}
