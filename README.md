# AgroConnet

API REST de **AgroConnet** desarrollada con **.NET 8**, ASP.NET Core, Entity Framework Core y SQL Server para administrar productos e imágenes.

## Funcionalidades

- Crear, consultar, actualizar y eliminar productos.
- Guardar y eliminar imágenes de productos.
- Exponer las imágenes mediante archivos estáticos.
- Documentar y probar la API con Swagger.
- Configurar CORS para un frontend permitido.

## Tecnologías

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core 9
- SQL Server
- Swagger / OpenAPI

## Estructura del proyecto

```text
CrudProducts.sln
├── CrudProducts.Api
│   ├── Controllers
│   │   └── ProductsController.cs
│   ├── Properties
│   │   └── launchSettings.json
│   ├── wwwroot
│   │   └── images
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── CrudProducts.Api.csproj
│   ├── CrudProducts.Api.http
│   └── Program.cs
├── CrudProducts.Application
│   ├── DTOs
│   │   └── ProductDto.cs
│   ├── Mappers
│   │   └── ProductMapper.cs
│   └── Services
│       └── ProductService.cs
├── CrudProducts.Core
│   ├── Entities
│   │   └── Product.cs
│   └── Interfaces
│       ├── Repositories
│       │   └── IProductRepository.cs
│       └── Services
│           └── IFileService.cs
└── CrudProducts.Infrastructure
    ├── Migrations
    ├── Persistence
    │   └── AppDBContext.cs
    ├── Repositories
    │   └── ProductRepository.cs
    └── Services
        └── FileService.cs
```

### Responsabilidad de cada capa

- **Core:** contiene la entidad `Product` y los contratos o interfaces del dominio.
- **Application:** contiene DTOs, conversiones y la lógica de aplicación mediante `ProductService`.
- **Infrastructure:** contiene Entity Framework Core, el repositorio, las migraciones y el almacenamiento de imágenes.
- **API:** expone los controladores HTTP y configura servicios, CORS, Swagger y la base de datos.

## Uso de Programación Orientada a Objetos (POO)

El proyecto utiliza POO para organizar responsabilidades y reducir el acoplamiento.

### Clases

- `Product` representa un producto del dominio.
- `ProductsController` recibe las solicitudes HTTP.
- `ProductService` contiene la lógica de aplicación.
- `ProductRepository` accede a la base de datos.
- `FileService` administra las imágenes.
- `AppDbContext` configura Entity Framework Core.

### Encapsulación

Las clases mantienen sus dependencias en campos privados. Por ejemplo, `ProductService` conserva `IProductRepository` e `IFileService` como campos de solo lectura, mientras que `Product` expone sus datos mediante propiedades públicas como `Nombre`, `Precio` y `Cantidad`.

### Abstracción

Las interfaces describen operaciones sin revelar su implementación:

- `IProductService` define las operaciones disponibles para productos.
- `IProductRepository` define las operaciones de persistencia.
- `IFileService` define las operaciones para guardar y eliminar imágenes.

De esta manera, las capas superiores pueden trabajar con abstracciones en lugar de depender directamente de SQL Server o del sistema de archivos.

### Herencia

Las clases reutilizan comportamiento proporcionado por ASP.NET Core y Entity Framework Core:

- `ProductsController` hereda de `ControllerBase`.
- `AppDbContext` hereda de `DbContext`.
- Las migraciones heredan de `Migration`.

Además, `AppDbContext` sobrescribe `OnModelCreating` para configurar las entidades y sus relaciones.

### Implementación de interfaces y polimorfismo

Las implementaciones concretas cumplen sus interfaces correspondientes:

- `ProductRepository : IProductRepository`
- `ProductService : IProductService`
- `FileService : IFileService`

Estas implementaciones se registran en `Program.cs` mediante inyección de dependencias:

```csharp
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IFileService, FileService>();
```

Así, por ejemplo, `ProductService` recibe una interfaz `IProductRepository`. ASP.NET Core decide cuál implementación concreta utilizar. Esto permite reemplazar o modificar una implementación sin alterar las clases que la consumen.

### Composición

Las clases colaboran mediante composición e inyección de dependencias. Por ejemplo, `ProductsController` contiene un `IProductService`, y `ProductService` utiliza `IProductRepository` e `IFileService` para completar sus operaciones.

## Requisitos previos

- SDK de .NET 8.
- SQL Server disponible localmente o en contenedor.
- Visual Studio 2022 o Visual Studio Code con la extensión de C#.

## Configuración de la base de datos

La cadena de conexión se encuentra en `CrudProducts.Api/appsettings.json`:

```json
"DefaultConnection": "Server=localhost,1433;Database=Products;User Id=sa;Password=Admin1234!;TrustServerCertificate=True;"
```

Cámbiala si tu servidor SQL Server usa otro host, puerto, usuario o contraseña.

Desde la raíz del proyecto, aplica las migraciones:

```powershell
dotnet ef database update --project CrudProducts.Infrastructure --startup-project CrudProducts.Api
```

Si el comando no reconoce `dotnet ef`, instale la herramienta:

```powershell
dotnet tool install --global dotnet-ef
```

## Ejecutar el proyecto

### Desde la terminal

Desde la raíz del repositorio:

```powershell
dotnet restore
dotnet build
dotnet run --project CrudProducts.Api
```

### Desde Visual Studio

1. Abre `CrudProducts.sln`.
2. Configura `CrudProducts.Api` como proyecto de inicio.
3. Ejecuta con `F5` o el botón de ejecución.

### Direcciones habituales

- Swagger HTTP: `http://localhost:5005/swagger`
- API HTTP: `http://localhost:5005`
- API HTTPS: `https://localhost:7117`

Las URLs exactas pueden variar según el perfil definido en `CrudProducts.Api/Properties/launchSettings.json`.

## Endpoints principales

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/Products` | Obtiene todos los productos |
| `GET` | `/api/Products/{id}` | Obtiene un producto por ID |
| `POST` | `/api/Products` | Crea un producto |
| `PUT` | `/api/Products/{id}` | Actualiza un producto |
| `DELETE` | `/api/Products/{id}` | Elimina un producto |

Las operaciones `POST` y `PUT` utilizan `multipart/form-data`, porque permiten enviar la información del producto junto con una imagen opcional.

Las imágenes guardadas quedan disponibles bajo `wwwroot/images` y se sirven como archivos estáticos.

## Compilar y publicar

```powershell
dotnet build CrudProducts.sln
dotnet publish CrudProducts.Api/CrudProducts.Api.csproj -c Release -o ./publish
```
