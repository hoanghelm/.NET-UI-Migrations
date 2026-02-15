using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.Common.Extensions;
using eCommmerce.Common.Models;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public abstract class BaseApiController : ControllerBase
{
    protected Guid CurrentUserId => User.GetUserId() ?? Guid.Empty;

    protected IActionResult ToResponse(ServiceResult result)
    {
        if (result.IsSuccess)
            return Ok(ApiResponse.Ok());
        return BadRequest(ApiResponse.Fail(result.Errors.ToArray()));
    }

    protected IActionResult ToResponse<T>(ServiceResult<T> result)
    {
        if (result.IsSuccess)
            return Ok(ApiResponse<T>.Ok(result.Data!));
        return BadRequest(ApiResponse<T>.Fail(result.Errors.ToArray()));
    }
}
