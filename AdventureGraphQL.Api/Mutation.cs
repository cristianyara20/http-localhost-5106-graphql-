// ───────────────────────────────────────────────────────────────
// Paso 9 — Implementar el tipo Mutation
// Paso 10 — Manejo de errores consistente (validación + payloads)
//
// Cada mutación:
//   1. Valida los datos de entrada.
//   2. Si hay errores, devuelve un Payload con la lista de errores.
//   3. Si todo es válido, ejecuta la operación y devuelve el
//      Payload con la entidad afectada.
// ───────────────────────────────────────────────────────────────
using AdventureGraphQL.Api.Data;
using AdventureGraphQL.Api.Data.Entities;
using AdventureGraphQL.Api.GraphQL.InputTypes;
using AdventureGraphQL.Api.GraphQL.Payloads;
using AdventureGraphQL.Api.GraphQL.Errors;
using HotChocolate;
using HotChocolate.Subscriptions;
using Microsoft.EntityFrameworkCore;

namespace AdventureGraphQL.Api;

public class Mutation
{
    // ── CREATE ───────────────────────────────────────────────────

    /// <summary>
    /// Crea un producto nuevo con validación de campos requeridos.
    /// </summary>
    public async Task<ProductPayload> CreateProduct(
        CreateProductInput input,
        AdventureWorksContext context,
        [Service] ITopicEventSender sender,
        CancellationToken ct)
    {
        // ── Validación ──────────────────────────────────────────
        var errors = new List<UserError>();

        if (string.IsNullOrWhiteSpace(input.Name))
            errors.Add(new UserError("El nombre del producto es obligatorio.", "NAME_REQUIRED"));

        if (string.IsNullOrWhiteSpace(input.ProductNumber))
            errors.Add(new UserError("El número de producto es obligatorio.", "PRODUCT_NUMBER_REQUIRED"));

        if (input.ListPrice < 0)
            errors.Add(new UserError("El precio de lista no puede ser negativo.", "INVALID_PRICE"));

        if (input.SafetyStockLevel <= 0)
            errors.Add(new UserError("El nivel de stock de seguridad debe ser mayor a cero.", "INVALID_STOCK"));

        if (input.ReorderPoint <= 0)
            errors.Add(new UserError("El punto de reorden debe ser mayor a cero.", "INVALID_REORDER"));

        if (input.SellStartDate < DateTime.Today)
            errors.Add(new UserError("La fecha de inicio de venta no puede ser pasada.", "INVALID_DATE"));

        // Si existe algún producto con el mismo número, rechazar
        if (await context.Products.AnyAsync(p => p.ProductNumber == input.ProductNumber, ct))
            errors.Add(new UserError(
                $"Ya existe un producto con el número '{input.ProductNumber}'.",
                "DUPLICATE_PRODUCT_NUMBER"));

        if (errors.Count > 0)
            return new ProductPayload(errors);

        // ── Creación ────────────────────────────────────────────
        var product = new Product
        {
            Name = input.Name,
            ProductNumber = input.ProductNumber,
            ListPrice = input.ListPrice,
            StandardCost = input.StandardCost,
            SafetyStockLevel = input.SafetyStockLevel,
            ReorderPoint = input.ReorderPoint,
            DaysToManufacture = input.DaysToManufacture,
            SellStartDate = input.SellStartDate,
            Color = input.Color,
            Size = input.Size,
            ProductLine = input.ProductLine,
            Class = input.Class,
            Style = input.Style,
            ProductSubcategoryID = input.ProductSubcategoryID,
            MakeFlag = true,
            FinishedGoodsFlag = true,
            rowguid = Guid.NewGuid(),
            ModifiedDate = DateTime.UtcNow
        };

        context.Products.Add(product);
        await context.SaveChangesAsync(ct);

        var payload = new ProductPayload(product);

        // Notificar a los suscriptores en tiempo real
        await sender.SendAsync(nameof(Subscription.OnProductAdded), payload, ct);

        return payload;
    }

    // ── UPDATE ───────────────────────────────────────────────────

    /// <summary>
    /// Actualiza un producto existente (actualización parcial).
    /// Solo se modifican los campos proporcionados (no-null).
    /// </summary>
    public async Task<ProductPayload> UpdateProduct(
        int id,
        UpdateProductInput input,
        AdventureWorksContext context)
    {
        var product = await context.Products.FindAsync(id);

        if (product is null)
            return new ProductPayload(
                new UserError($"No se encontró el producto con ID {id}.", "PRODUCT_NOT_FOUND"));

        // ── Validación de campos proporcionados ─────────────────
        var errors = new List<UserError>();

        if (input.Name is not null && string.IsNullOrWhiteSpace(input.Name))
            errors.Add(new UserError("El nombre no puede estar vacío.", "NAME_EMPTY"));

        if (input.ListPrice.HasValue && input.ListPrice < 0)
            errors.Add(new UserError("El precio de lista no puede ser negativo.", "INVALID_PRICE"));

        if (input.ProductNumber is not null)
        {
            var duplicate = await context.Products
                .AnyAsync(p => p.ProductNumber == input.ProductNumber && p.ProductId != id);
            if (duplicate)
                errors.Add(new UserError(
                    $"Ya existe otro producto con el número '{input.ProductNumber}'.",
                    "DUPLICATE_PRODUCT_NUMBER"));
        }

        if (errors.Count > 0)
            return new ProductPayload(errors);

        // ── Aplicar cambios parciales ───────────────────────────
        if (input.Name is not null) product.Name = input.Name;
        if (input.ProductNumber is not null) product.ProductNumber = input.ProductNumber;
        if (input.ListPrice.HasValue) product.ListPrice = input.ListPrice.Value;
        if (input.StandardCost.HasValue) product.StandardCost = input.StandardCost.Value;
        if (input.SafetyStockLevel.HasValue) product.SafetyStockLevel = input.SafetyStockLevel.Value;
        if (input.ReorderPoint.HasValue) product.ReorderPoint = input.ReorderPoint.Value;
        if (input.DaysToManufacture.HasValue) product.DaysToManufacture = input.DaysToManufacture.Value;
        if (input.SellStartDate.HasValue) product.SellStartDate = input.SellStartDate.Value;
        if (input.Color is not null) product.Color = input.Color;
        if (input.Size is not null) product.Size = input.Size;
        if (input.ProductLine is not null) product.ProductLine = input.ProductLine;
        if (input.Class is not null) product.Class = input.Class;
        if (input.Style is not null) product.Style = input.Style;
        if (input.ProductSubcategoryID.HasValue) product.ProductSubcategoryID = input.ProductSubcategoryID.Value;

        product.ModifiedDate = DateTime.UtcNow;

        await context.SaveChangesAsync();

        return new ProductPayload(product);
    }

    // ── DELETE ───────────────────────────────────────────────────

    /// <summary>
    /// Elimina un producto por su ID.
    /// Verifica que no tenga órdenes de venta asociadas.
    /// </summary>
    public async Task<DeletePayload> DeleteProduct(
        int id,
        AdventureWorksContext context)
    {
        var product = await context.Products
            .Include(p => p.SalesOrderDetails)
            .FirstOrDefaultAsync(p => p.ProductId == id);

        if (product is null)
            return new DeletePayload(
                new UserError($"No se encontró el producto con ID {id}.", "PRODUCT_NOT_FOUND"));

        // Validar integridad referencial
        if (product.SalesOrderDetails.Count > 0)
            return new DeletePayload(
                new UserError(
                    "No se puede eliminar: el producto tiene órdenes de venta asociadas.",
                    "HAS_RELATED_ORDERS"));

        context.Products.Remove(product);
        await context.SaveChangesAsync();

        return new DeletePayload(success: true);
    }

    // ── UPDATE PRICE (PASO 10 — ERRORES TIPADOS) ─────────────────

    /// <summary>
    /// Actualiza el precio de un producto. Lanza una excepción tipada si no se encuentra.
    /// HotChocolate intercepta la excepción mediante el atributo [Error] y genera la unión en el esquema.
    /// </summary>
    [Error(typeof(ProductNotFoundException))]
    public async Task<Product> UpdatePriceAsync(
        int id,
        decimal newPrice,
        AdventureWorksContext context,
        CancellationToken ct)
    {
        if (newPrice < 0)
            throw new GraphQLException(
                ErrorBuilder.New()
                    .SetMessage("El precio no puede ser negativo.")
                    .SetCode("INVALID_PRICE")
                    .Build());

        var product = await context.Products.FindAsync(new[] { id }, ct)
            ?? throw new ProductNotFoundException(id);

        product.ListPrice = newPrice;
        await context.SaveChangesAsync(ct);

        return product;
    }
}
