using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repository
{
    public class FileService : IFileService
    {
        public async Task<string> SaveImageAsync(IFormFile file)
        {
            var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "product-images");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/product-images/{fileName}";
        }
        public Task<bool> DeleteImageFromFolder(string imageUrl)
        {
            // wwwroot ka root path
           // var wwwRootPath = _webHostEnvironment.WebRootPath;

            // Image URL se leading slash hatao, aur path separator fix karo
            var relativePath = imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);

            // Full path generate karo (e.g. wwwroot/product-images/filename.jpg)
            var filePath = Path.Combine("wwwroot", relativePath);

            // Agar file exist karti ho to delete karo
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }
    }
}
