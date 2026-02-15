using eCommmerce.BusinessLogics.EF.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace eCommmerce.Filters;

public class CurrentUserFilter : IAsyncActionFilter
{
    private readonly ICurrentUserService _currentUser;
    private readonly IAuthService _authService;

    public CurrentUserFilter(ICurrentUserService currentUser, IAuthService authService)
    {
        _currentUser = currentUser;
        _authService = authService;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (_currentUser.IsAuthenticated && _currentUser.UserId.HasValue)
        {
            var result = await _authService.GetCurrentUserAsync(_currentUser.UserId.Value);
            if (result.IsSuccess && context.Controller is Controller controller)
            {
                controller.ViewBag.CurrentUser = result.Data;
            }
        }

        await next();
    }
}
