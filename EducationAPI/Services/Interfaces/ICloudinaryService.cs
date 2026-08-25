using Application.Services.Settings;
using Domain.Results;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace Application.Services.Interfaces
{
    public interface ICloudinaryService
    {
        Task<Result<UploadImageResponse>> AddImageAsync(IFormFile file);
        Task<Result<UploadImageResponse>> UpdateImageAsync(IFormFile file, string publicId);
        Task<bool> RemoveImageAsync(string publicId);
    }
}
