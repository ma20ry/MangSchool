using Microsoft.AspNetCore.Http;

namespace Application.Helper.savefile
{
    public interface ISaveFile
    {
        Task<string> SaveFileAsync(string folderName, IFormFile file);

        Task<string> GetFileAsync(string filePath);
    }
}