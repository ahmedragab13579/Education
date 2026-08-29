using Application.Catalog.Dtos.Responses;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Errors;
using Domain.Results;
using Infrastructure.Persistence;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Catalog.Commands.CreateCourse
{
    public class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, Result<CourseDto>>
    {
        private readonly AppDbContext _context;
        private readonly ICloudinaryService _cloudinaryService;

        public CreateCourseCommandHandler(AppDbContext context, ICloudinaryService cloudinaryService)
        {
            _context = context;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<Result<CourseDto>> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
        {
            string imageUrl = string.Empty;
            string imagePublicId = string.Empty;

            if (request.ImageFile != null && request.ImageFile.Length > 0)
            {
                var uploadResult = await _cloudinaryService.AddImageAsync(request.ImageFile);
                if (!uploadResult.IsSuccess)
                {
                    return Result<CourseDto>.Fail(uploadResult.Code, uploadResult.Error);
                }

                imageUrl = uploadResult.Data?.Url ?? string.Empty;
                imagePublicId = uploadResult.Data?.PublicId ?? string.Empty;
            }

            var course = new Course(
                request.Title,
                request.Description,
                request.Price,
                request.InstructorName,
                request.Category,
                request.Link,
                imageUrl,
                imagePublicId
            );

            _context.Set<Course>().Add(course);
            await _context.SaveChangesAsync(cancellationToken);

            var dto = new CourseDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                Price = course.Price,
                ImageUrl = course.ImageUrl,
                Rating = course.Rating,
                InstructorName = course.InstructorName,
                Category = course.Category,
                Link = course.Link,
                LessonCount = 0,
                CreatedAt = course.CreatedAt
            };

            return Result<CourseDto>.Success(AppMessageCodes.COURSE_CREATED, dto);
        }
    }
}
