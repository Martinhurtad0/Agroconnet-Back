namespace CrudProducts.Core.Entities
{
    public class Product
    {
        public Guid Id { get; set; } = Guid.NewGuid();  // Identificador único
        public string Nombre { get; set; } = null!;      // Nombre del producto
        public decimal Precio { get; set; }              // Precio del producto
        public decimal Cantidad { get; set; }            // Cantidad numérica
        public string Unidad { get; set; } = null!;      // Unidad de medida (kg, gramo, etc.)
        public string Proveedor { get; set; } = null!;   // Nombre del proveedor
        public string? Descripcion { get; set; }         // Descripción opcional
        public string? Imagen { get; set; }              // URL o nombre de archivo de la imagen
    }
}
