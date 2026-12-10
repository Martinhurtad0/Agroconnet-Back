using CrudProducts.Application.DTOs;
using CrudProducts.Core.Entities;

namespace CrudProducts.Application.Mappers
{
    public static class ProductMapper
    {
        public static ProductDto ToDto(this Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Nombre = product.Nombre,
                Precio = product.Precio,
                Cantidad = product.Cantidad,
                Unidad = product.Unidad,
                Proveedor = product.Proveedor,
                Descripcion = product.Descripcion,
                ImagenUrl = product.Imagen
            };
        }

        public static Product ToEntity(this CreateProductDto dto)
        {
            return new Product
            {
                Id = Guid.NewGuid(),
                Nombre = dto.Nombre,
                Precio = dto.Precio,
                Cantidad = dto.Cantidad,
                Unidad = dto.Unidad,
                Proveedor = dto.Proveedor,
                Descripcion = dto.Descripcion,
                Imagen = null // Se asignará después de guardar el archivo
            };
        }

        public static Product ToEntity(this UpdateProductDto dto)
        {
            return new Product
            {
                Id = dto.Id,
                Nombre = dto.Nombre,
                Precio = dto.Precio,
                Cantidad = dto.Cantidad,
                Unidad = dto.Unidad,
                Proveedor = dto.Proveedor,
                Descripcion = dto.Descripcion,
                Imagen = null // Se asignará después de guardar el archivo
            };
        }
    }
}