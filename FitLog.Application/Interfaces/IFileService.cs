using Microsoft.AspNetCore.Http;

namespace FitLog.Application.Interfaces
{
    public interface IFileService
    {
        Task<string> SaveFileAsync(IFormFile fiel, string folder);
        void DeleteFile(string filePath);
    }
}
