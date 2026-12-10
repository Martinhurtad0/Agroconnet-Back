using CrudProducts.Application.DTOs;
using CrudProducts.Application.Mappers;
using CrudProducts.Core.Interfaces.Repositories;
using CrudProducts.Core.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;

namespace CrudProducts.Application.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<ProductDto?> GetProductByIdAsync(Guid id);
        Task<ProductDto> CreateProductAsync(CreateProductDto productDto);
        Task<ProductDto?> UpdateProductAsync(UpdateProductDto productDto);
        Task<bool> DeleteProductAsync(Guid id);
    }

    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IFileService _fileService;
        private readonly string _baseUrl;

        public ProductService(
            IProductRepository productRepository, 
            IFileService fileService,
            IHttpContextAccessor httpContextAccessor)
        {
            _productRepository = productRepository;
            _fileService = fileService;
            
            var request = httpContextAccessor.HttpContext?.Request;
            _baseUrl = $"{request?.Scheme}://{request?.Host}";
        }

        private string GetFullImageUrl(string? fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return string.Empty;
            return $"{_baseUrl}/images/{fileName}";
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllAsync();
            return products.Select(p => p.ToDto()).Select(dto =>
            {
                dto.ImagenUrl = GetFullImageUrl(dto.ImagenUrl);
                return dto;
            });
        }

        public async Task<ProductDto?> GetProductByIdAsync(Guid id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return null;
            
            var dto = product.ToDto();
            dto.ImagenUrl = GetFullImageUrl(dto.ImagenUrl);
            return dto;
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto productDto)
        {
            string? fileName = null;
            if (productDto.ImagenFile is not null)
            {
                fileName = await _fileService.SaveImageAsync(productDto.ImagenFile);
            }

            var product = productDto.ToEntity();
            product.Imagen = fileName;
            
            var createdProduct = await _productRepository.CreateAsync(product);
            var dto = createdProduct.ToDto();
            dto.ImagenUrl = GetFullImageUrl(fileName);
            return dto;
        }

        public async Task<ProductDto?> UpdateProductAsync(UpdateProductDto productDto)
        {
            var existingProduct = await _productRepository.GetByIdAsync(productDto.Id);
            if (existingProduct == null) return null;

            if (productDto.ImagenFile is not null)
            {
                // Eliminar la imagen anterior si existe
                if (!string.IsNullOrEmpty(existingProduct.Imagen))
                {
                    _fileService.DeleteImage(existingProduct.Imagen);
                }
                
                // Guardar la nueva imagen
                var fileName = await _fileService.SaveImageAsync(productDto.ImagenFile);
                existingProduct.Imagen = fileName;
            }

            // Actualizar los demás campos
            existingProduct.Nombre = productDto.Nombre;
            existingProduct.Precio = productDto.Precio;
            existingProduct.Cantidad = productDto.Cantidad;
            existingProduct.Unidad = productDto.Unidad;
            existingProduct.Proveedor = productDto.Proveedor;
            existingProduct.Descripcion = productDto.Descripcion;

            var updatedProduct = await _productRepository.UpdateAsync(existingProduct);
            if (updatedProduct == null) return null;
            
            var dto = updatedProduct.ToDto();
            dto.ImagenUrl = GetFullImageUrl(updatedProduct.Imagen);
            return dto;
        }

        public async Task<bool> DeleteProductAsync(Guid id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product != null && !string.IsNullOrEmpty(product.Imagen))
            {
                _fileService.DeleteImage(product.Imagen);
            }
            
            return await _productRepository.DeleteAsync(id);
        }
    }
}