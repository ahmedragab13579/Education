using Application.Orders.Commands.ProcessCheckout;
using Domain.Errors;
using Domain.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Controllers
{
    [ApiController]
    [Route("api/checkout")]
    [Authorize]
    public class CheckoutController : ControllerBase
    {
        private readonly ISender _mediator;

        public CheckoutController(ISender mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            var command = new ProcessCheckoutCommand();
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        private IActionResult HandleResult<T>(Result<T> result)
        {
            if (result.IsSuccess)
                return Ok(result);

            return result.Error switch
            {
                ErrorType.Unauthorized => Unauthorized(result),
                ErrorType.Forbidden   => StatusCode(403, result),
                ErrorType.NotFound    => NotFound(result),
                ErrorType.Conflict    => Conflict(result),
                ErrorType.Validation  => BadRequest(result),
                _                     => BadRequest(result)
            };
        }
    }
}
