using Application.Cart.Commands.AddItemToCart;
using Application.Cart.Commands.ClearCart;
using Application.Cart.Commands.RemoveItemFromCart;
using Application.Cart.Dtos.Requests;
using Application.Cart.Queries.GetActiveCart;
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
    [Route("api/cart")]
    [Authorize] // All cart endpoints require authentication — Students only
    public class CartController : ControllerBase
    {
        private readonly ISender _mediator;

        public CartController(ISender mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var query = new GetActiveCartQuery();
            var result = await _mediator.Send(query);
            return HandleResult(result);
        }

        [HttpPost("items")]
        public async Task<IActionResult> AddItem([FromBody] AddItemToCartRequest request)
        {
            var command = new AddItemToCartCommand(request.CourseId);
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        [HttpDelete("items/{courseId:guid}")]
        public async Task<IActionResult> RemoveItem(Guid courseId)
        {
            var command = new RemoveItemFromCartCommand(courseId);
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        [HttpDelete]
        public async Task<IActionResult> ClearCart()
        {
            var command = new ClearCartCommand();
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
