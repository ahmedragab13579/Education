using Application.Catalog.Commands.AddLessonToCourse;
using Application.Catalog.Commands.CreateCourse;
using Application.Catalog.Commands.DeactivateCourse;
using Application.Catalog.Commands.UpdateCourse;
using Application.Catalog.Dtos.Requests;
using Application.Catalog.Queries.GetCourseById;
using Application.Catalog.Queries.GetCourseCategories;
using Application.Catalog.Queries.GetCoursesWithPagination;
using Application.Catalog.Queries.GetTopRatedCourses;
using Application.Services;
using Application.Services.Interfaces;
using Domain.Errors;
using Domain.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Controllers
{
    [ApiController]
    [Route("api/courses")]
    public class CoursesController : ControllerBase
    {
        private readonly ISender _mediator;
        private readonly ICloudinaryService _cloudinaryService;

        public CoursesController(ISender mediator, ICloudinaryService cloudinaryService)
        {
            _mediator = mediator;
            _cloudinaryService = cloudinaryService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetCourses(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] decimal? minPrice = null,
            [FromQuery] decimal? maxPrice = null)
        {
            var query = new GetCoursesWithPaginationQuery(page, pageSize, searchTerm, minPrice, maxPrice);
            var result = await _mediator.Send(query);
            return HandleResult(result);
        }

        [HttpGet("categories")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCourseCategories()
        {
            var query = new GetCourseCategoriesQuery();
            var result = await _mediator.Send(query);
            return HandleResult(result);
        }

        [HttpGet("top-rated")]
        [AllowAnonymous]
        public async Task<IActionResult> GetTopRatedCourses([FromQuery] int count = 5)
        {
            var query = new GetTopRatedCoursesQuery(count);
            var result = await _mediator.Send(query);
            return HandleResult(result);
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCourseById(Guid id)
        {
            var query = new GetCourseByIdQuery(id);
            var result = await _mediator.Send(query);
            return HandleResult(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateCourse([FromForm] CreateCourseRequest request)
        {
            var command = new CreateCourseCommand(
                request.Title,
                request.Description,
                request.Price,
                request.InstructorName,
                request.Category,
                request.Link,
                request.ImageFile
            );

            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateCourse(Guid id, [FromForm] UpdateCourseRequest request)
        {
            var command = new UpdateCourseCommand(
                id,
                request.Title,
                request.Description,
                request.Price,
                request.InstructorName,
                request.Category,
                request.Link,
                request.ImageFile
            );

            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeactivateCourse(Guid id)
        {
            var command = new DeactivateCourseCommand(id);
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        [HttpPost("{id:guid}/lessons")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddLesson(Guid id, [FromBody] AddLessonRequest request)
        {
            var command = new AddLessonToCourseCommand(
                id,
                request.Title,
                request.DurationInMinutes,
                request.VideoUrl,
                request.Link,
                request.IsFreePreview,
                request.Order
            );

            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        [HttpPost("upload-image")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UploadCourseImage(IFormFile file)
        {
            var result = await _cloudinaryService.AddImageAsync(file);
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
