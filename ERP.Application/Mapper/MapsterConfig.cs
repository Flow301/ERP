using ERP.Domain.DTO;
using ERP.Domain.Entities;
using Mapster;
using static System.Net.Mime.MediaTypeNames;

namespace ERP.Application.Mapper;

public static class MapsterConfig
{
    // Regla de negocio: por debajo de este stock el producto se considera "Bajo"
    public const int LowStockLimit = 15;

    //Reto: Montos de una línea, redondeados a 2 decimales (24.99 × 13 % = 3.2487 → 3.25)
    public static decimal LineSubtotal(InvoiceItem item) =>
        Math.Round(item.Price * item.Quantity, 2, MidpointRounding.AwayFromZero);
    //Reto:
    public static decimal LineTax(InvoiceItem item) =>
        Math.Round(item.Price * item.Quantity * item.Tax.Percentage / 100, 2, MidpointRounding.AwayFromZero);

    // Carpeta pública donde UseStaticFiles sirve las imágenes (wwwroot/images/products)
    public const string ProductImagesUrl = "/images/products/";
    public static void RegisterMaps()
    {
        // =====================================================================
        // NUEVO: Product → ProductListDto (listas)
        // =====================================================================
        TypeAdapterConfig<Product, ProductListDto>
            .NewConfig()
            // IdProduct, ProductName, Price y StockQuantity se copian solos (mismo nombre)
            // Datos de las relaciones cargadas con Include en el repositorio
            .Map(dest => dest.CategoryName, src => src.Category.CategoryName)
            .Map(dest => dest.WarehouseName, src => src.Warehouse.WarehouseName)
           // Campo calculado
           .Map(dest => dest.InventoryValue, src => src.Price * src.StockQuantity)
           .Map(dest => dest.ImageUrl, src => string.IsNullOrEmpty(src.Image) ? null : ProductImagesUrl + src.Image);

        // =====================================================================
        // Product → ProductDetailDto (detalle)
        // =====================================================================
        TypeAdapterConfig<Product, ProductDetailDto>
            .NewConfig()
            // ----- Laboratorio anterior (se conservan) -----
            // Tienen el mismo nombre en la entidad y en el DTO, así que Mapster las copiaría solo;
            // se dejan explícitas como referencia.
            .Map(dest => dest.IdProduct, src => src.IdProduct)
            .Map(dest => dest.Description, src => src.Description)
            .Map(dest => dest.StockQuantity, src => src.StockQuantity)
            .Map(dest => dest.Image, src => src.Image)
            .Map(dest => dest.ProductName, src => src.ProductName)
            .Map(dest => dest.InsertDate, src => src.InsertDate)
            .Map(dest => dest.Status, src => src.Status)
            .Map(dest => dest.Price, src => src.Price)
            // .TwoWays() se quita: solo se mapea de entidad a DTO, y los campos calculados no tienen camino de regreso

            // ----- NUEVO: relaciones -----
            // Category → CategoryListDto y Warehouse → WarehouseDto se mapean solos (DTOs anidados por convención).
            // Relación N:N: se omite la tabla intermedia ProductSupplier y se entrega la lista de proveedores
            .Map(dest => dest.Suppliers,
                 src => src.ProductSuppliers.Select(ps => ps.Supplier).OrderBy(s => s.SupplierName))

            // ----- NUEVO: campos calculados -----
            .Map(dest => dest.SupplierCount, src => src.ProductSuppliers.Count)
            .Map(dest => dest.StockStatus, src => src.StockQuantity < LowStockLimit ? "Bajo" : "Disponible")
            .Map(dest => dest.ImageUrl, src => string.IsNullOrEmpty(src.Image) ? null : ProductImagesUrl + src.Image);


        // =====================================================================
        // RETO: InvoiceItem → InvoiceItemDto (una línea)
        // =====================================================================
        TypeAdapterConfig<InvoiceItem, InvoiceItemDto>
            .NewConfig()
            // IdProduct, Price y Quantity se copian solos (mismo nombre)
            .Map(dest => dest.ProductName, src => src.Product.ProductName)
            .Map(dest => dest.Subtotal, src => LineSubtotal(src))
            .Map(dest => dest.Tax, src => LineTax(src))       // explícito: en la entidad, Tax es la relación
            .Map(dest => dest.Total, src => LineSubtotal(src) + LineTax(src));

        // =====================================================================
        // RETO: Invoice → InvoiceDetailDto (factura completa)
        // =====================================================================
        TypeAdapterConfig<Invoice, InvoiceDetailDto>
            .NewConfig()
            // IdInvoice e InvoiceDate se copian solos
            .Map(dest => dest.CustomerFullName,
                 src => src.Customer.FirstName + " " + src.Customer.Surname + " " + src.Customer.LastName)
            .Map(dest => dest.Items, src => src.InvoiceItems.OrderBy(ii => ii.LineNumber))   // usa el mapeo de arriba
            .Map(dest => dest.Subtotal, src => src.InvoiceItems.Sum(ii => LineSubtotal(ii)))
            .Map(dest => dest.Tax, src => src.InvoiceItems.Sum(ii => LineTax(ii)))
            .Map(dest => dest.Total, src => src.InvoiceItems.Sum(ii => LineSubtotal(ii) + LineTax(ii)));

        // =====================================================================
        // Supplier (CRUD)
        // Entidad → DTO de salida (SupplierListDto, SupplierDetailDto): mismos nombres,
        // Mapster los copia solo; no necesitan configuración.
        // DTO de entrada → entidad: se ignoran explícitamente los campos que el cliente NO envía.
        // =====================================================================
        TypeAdapterConfig<SupplierCreateDto, Supplier>
            .NewConfig()
            .Ignore(dest => dest.IdSupplier)       // lo asigna el repositorio
            .Ignore(dest => dest.Status);          // lo asigna el servicio: todo proveedor nuevo nace activo

        TypeAdapterConfig<SupplierUpdateDto, Supplier>
            .NewConfig()
            .Ignore(dest => dest.IdSupplier);      // viene de la ruta, no del body

        // =====================================================================
        // Warehouse (CRUD)
        // Entidad → WarehouseDto: mismos nombres, Mapster los copia solo.
        // DTO de entrada → entidad: IdWarehouse no viene del cliente.
        // =====================================================================
        TypeAdapterConfig<WarehouseCreateDto, Warehouse>
            .NewConfig()
            .Ignore(dest => dest.IdWarehouse);     // lo asigna el repositorio

        TypeAdapterConfig<WarehouseUpdateDto, Warehouse>
            .NewConfig()
            .Ignore(dest => dest.IdWarehouse);     // viene de la ruta, no del body
        // =====================================================================
        // Product: DTOs de entrada → entidad (CRUD con relaciones)
        // Las propiedades simples y las llaves foráneas (IdCategory, IdWarehouse)
        // se copian solas. Se ignora lo que el cliente NO controla y las relaciones,
        // que el servicio arma o sincroniza a partir de SupplierIds.
        // =====================================================================
        TypeAdapterConfig<ProductCreateDto, Product>
            .NewConfig()
            .Ignore(dest => dest.IdProduct,           // lo asigna el repositorio
                    dest => dest.InsertDate,          // lo asigna el servicio
                    dest => dest.Status,              // todo producto nuevo nace activo
                    dest => dest.Category,            // basta con IdCategory
                    dest => dest.Warehouse,           // basta con IdWarehouse
                    dest => dest.ProductSuppliers)    // se arma con SupplierIds
            .Map(dest => dest.Image, src => src.Image ?? string.Empty);

        TypeAdapterConfig<ProductUpdateDto, Product>
            .NewConfig()
            .Ignore(dest => dest.IdProduct,
                    dest => dest.InsertDate,
                    dest => dest.Status,
                    dest => dest.Category,
                    dest => dest.Warehouse,
                    dest => dest.ProductSuppliers);    // se sincroniza en el servicio
                                                       //Image ?? string.Empty: si el cliente no envía imagen, se guarda una cadena vacía en lugar de null.

        // =====================================================================
        //  InvoiceCreateDto → Invoice (solo el encabezado; las líneas las arma el servicio)
        // =====================================================================
        TypeAdapterConfig<InvoiceCreateDto, Invoice>
            .NewConfig()
            .Ignore(dest => dest.InvoiceItems);
        TypeAdapterConfig<Category, CategoryDto>
            .NewConfig()
            .Map(dest => dest.ProductCount, src => src.Products.Count);

        // =====================================================================
        // User (lista, registro y actualización)
        // =====================================================================
        // Entidad → UserDto: RoleName sale de la relación (Include en el repositorio).
        // Password no existe en UserDto, así que nunca sale de la API.
        TypeAdapterConfig<User, UserDto>
            .NewConfig()
            .Map(dest => dest.RoleName, src => src.Role.RoleName);

        TypeAdapterConfig<UserCreateDto, User>
            .NewConfig()
            .Ignore(dest => dest.IdUser,        // lo asigna el repositorio (ValueGeneratedNever)
                    dest => dest.Password,      // el servicio guarda el hash BCrypt, nunca el texto plano
                    dest => dest.Status,        // todo usuario nuevo nace activo
                    dest => dest.Role,          // basta con IdRole
                    dest => dest.Invoices);

        TypeAdapterConfig<UserUpdateDto, User>
            .NewConfig()
            .Ignore(dest => dest.IdUser,        // viene de la ruta, no del body
                    dest => dest.Login,         // no se modifica
                    dest => dest.Password,      // no se modifica
                    dest => dest.Role,
                    dest => dest.Invoices);

        // Role → RoleDto: mismos nombres, Mapster los copia solo.
    }
}
