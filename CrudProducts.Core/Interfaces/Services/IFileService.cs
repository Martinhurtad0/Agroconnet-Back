namespace CrudProducts.Core.Interfaces.Services
{
    public interface IFileService
    {
        Task<string> SaveImageAsync(Microsoft.AspNetCore.Http.IFormFile file);
        void DeleteImage(string fileName);
    }
}