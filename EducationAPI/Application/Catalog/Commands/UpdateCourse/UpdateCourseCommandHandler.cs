using Application.Catalog.Dtos.Responses;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Errors;
using Domain.Results;
using Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Catalog.Commands.UpdateCourse
{
    public class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand, Result<CourseDto>>
    {
        private readonly AppDbContext _context;
        private readonly ICloudinaryService _cloudinaryService;

        public UpdateCourseCommandHandler(AppDbContext context, ICloudinaryService cloudinaryService)
        {
            _context = context;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<Result<CourseDto>> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
        {
            var course = await _context.Set<Course>()
                .Include(c => c.Lessons)
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

            if (course == null)
            {
                return Result<CourseDto>.Fail(AppMessageCodes.COURSE_NOT_FOUND, ErrorType.NotFound);
            }

            course.UpdateDetails(request.Title, request.Description, request.InstructorName, request.Category, request.Link);
            course.UpdatePrice(request.Price);

            if (request.ImageFile != null && request.ImageFile.Length > 0)
            {
                Result<Application.Services.UploadImageResponse> uploadResult;

                if (!string.IsNullOrWhiteSpace(course.ImagePublicId))
                {
                    uploadResult = await _cloudinaryService.UpdateImageAsync(request.ImageFile, course.ImagePublicId);
                }
                else
                {
                    uploadResult = await _cloudinaryService.AddImageAsync(request.ImageFile);
                }

                if (!uploadResult.IsSuccess)
                {
                    return Result<CourseDto>.Fail(uploadResult.Code, uploadResult.Error);
                }

                course.UpdateImage(uploadResult.Data?.Url ?? string.Empty, uploadResult.Data?.PublicId ?? string.Empty);
            }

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
                LessonCount = course.Lessons.Count,
                CreatedAt = course.CreatedAt
            };

            return Result<CourseDto>.Success(AppMessageCodes.COURSE_UPDATED, dto);
        }
    }
}
