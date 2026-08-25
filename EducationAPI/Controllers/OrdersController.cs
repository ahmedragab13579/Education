using Application.Orders.Queries.GetOrderDetails;
using Application.Orders.Queries.GetUserOrders;
using Domain.Errors;
using Domain.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Controllers
{
    [ApiController]
    [Route("api/orders")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly ISender _mediator;

        public OrdersController(ISender mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetUserOrders()
        {
            var query = new GetUserOrdersQuery();
            var result = await _mediator.Send(query);
            return HandleResult(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetOrderDetails(Guid id)
        {
            var query = new GetOrderDetailsQuery(id);
            var result = await _mediator.Send(query);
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
