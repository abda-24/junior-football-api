using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace JuniorFootball.Application.Interfaces.Services;

public interface IFileService
{
    Task<string> UploadImageAsync(IFormFile file);
    Task<string> UploadVideoAsync(IFormFile file);
    Task<string> UploadVideoToLocalAsync(IFormFile file); // الميثود الجديدة للرفع اللوكال
    Task<bool> DeleteFileAsync(string publicId);
}