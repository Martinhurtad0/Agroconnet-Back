using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using CrudProducts.Core.Interfaces.Services;

namespace CrudProducts.Infrastructure.Services
{
    public class FileService : IFileService
    {
        private readonly string _uploadsFolder;

        public FileService(IWebHostEnvironment environment)
        {
            _uploadsFolder = Path.Combine(environment.WebRootPath, "images");
            if (!Directory.Exists(_uploadsFolder))
            {
                Directory.CreateDirectory(_uploadsFolder);
            }
        }

        public async Task<string> SaveImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("No file provided");

            // Validar el tipo de archivo
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
                throw new ArgumentException("Invalid file type. Only jpg, jpeg, png, and gif are allowed.");

            // Generar un nombre único para el archivo
            var fileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(_uploadsFolder, fileName);

            // Guardar el archivo
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return fileName; // Retorna el nombre del archivo para guardarlo en la base de datos
        }

        public void DeleteImage(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return;

            var filePath = Path.Combine(_uploadsFolder, fileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}