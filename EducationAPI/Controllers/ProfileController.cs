using Application.Auth.Commands.DeleteAccount;
using Application.Auth.Commands.DeleteProfileImage;
using Application.Auth.Commands.UpdateProfile;
using Application.Auth.Commands.UpdateProfileImage;
using Application.Auth.Dtos.Requests;
using Application.Auth.Queries.GetMe;
using Domain.Errors;
using Domain.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Controllers
{
    [ApiController]
    [Route("api/profile")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly ISender _mediator;

        public ProfileController(ISender mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            var result = await _mediator.Send(new GetMeQuery());
            return HandleResult(result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
        {
            var command = new UpdateProfileCommand(
                request.FirstName,
                request.LastName,
                request.UserName
            );

            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        [HttpPost("image")]
        public async Task<IActionResult> UpdateProfileImage(IFormFile file)
        {
            var command = new UpdateProfileImageCommand(file);
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        [HttpDelete("image")]
        public async Task<IActionResult> DeleteProfileImage()
        {
            var command = new DeleteProfileImageCommand();
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteAccount([FromBody] DeleteAccountRequest request)
        {
            var command = new DeleteAccountCommand(request.Password);
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        private IActionResult HandleResult<T>(Result<T> result)
        {
            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return result.Error switch
            {
                ErrorType.Unauthorized => Unauthorized(result),
                ErrorType.Forbidden => StatusCode(403, result),
                ErrorType.NotFound => NotFound(result),
                ErrorType.Conflict => Conflict(result),
                ErrorType.Validation => BadRequest(result),
                _ => BadRequest(result)
            };
        }
    }
}
