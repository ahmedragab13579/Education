using Domain.Errors;
using Domain.Results;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers.HandleBaseController
{
    public class HandleBaseController : ControllerBase
    {

        protected IActionResult HandleResult<T>(Result<T> result)
        {
            if (result.IsSuccess)
                return Ok(new { message = result.Code, data = result.Data });

            return result.Error switch
            {
                ErrorType.NotFound => NotFound(new { Code = result.Code }),
                ErrorType.Conflict => Conflict(new { Code = result.Code }),
                ErrorType.Unauthorized => Unauthorized(new { Code = result.Code }),
                ErrorType.Forbidden => Forbid(),
                ErrorType.Validation => BadRequest(new { Code = result.Code }),
                _ => BadRequest(new { Code = result.Code })
            };
        }
    }
}
