using Microsoft.AspNetCore.Http;


namespace Application.Interfaces
{
    public interface IFileService
    {
        Task<string> SaveImageAsync(IFormFile file);
        Task<bool> DeleteImageFromFolder(string imageUrl);
    }

}
