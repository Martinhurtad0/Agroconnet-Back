using Microsoft.AspNetCore.Http;

namespace CrudProducts.Application.DTOs
{
    public class ProductDto
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public decimal Cantidad { get; set; }
        public string Unidad { get; set; } = string.Empty;
        public string Proveedor { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string? ImagenUrl { get; set; }
    }

    public class CreateProductDto
    {
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public decimal Cantidad { get; set; }
        public string Unidad { get; set; } = string.Empty;
        public string Proveedor { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public IFormFile? ImagenFile { get; set; }
    }

    public class UpdateProductDto
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public decimal Cantidad { get; set; }
        public string Unidad { get; set; } = string.Empty;
        public string Proveedor { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public IFormFile? ImagenFile { get; set; }
    }
}