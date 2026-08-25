using Application.Enrollments.Queries.GetLessonContent;
using Application.Enrollments.Queries.GetMyCourses;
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
    [Route("api/enrollments")]
    [Authorize]
    public class EnrollmentsController : ControllerBase
    {
        private readonly ISender _mediator;

        public EnrollmentsController(ISender mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("my-courses")]
        public async Task<IActionResult> GetMyCourses()
        {
            var query = new GetMyCoursesQuery();
            var result = await _mediator.Send(query);
            return HandleResult(result);
        }

        [HttpGet("courses/{courseId:guid}/lessons/{lessonId:guid}/play")]
        public async Task<IActionResult> GetLessonContent(Guid courseId, Guid lessonId)
        {
            var query = new GetLessonContentQuery(courseId, lessonId);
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
