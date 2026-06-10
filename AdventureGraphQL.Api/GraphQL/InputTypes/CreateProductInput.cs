// ───────────────────────────────────────────────────────────────
// Paso 8 — Definir entradas (input types)
// Record que representa los datos necesarios para CREAR un producto.
// HotChocolate lo expone automáticamente como un input type en el
// esquema GraphQL.
// ───────────────────────────────────────────────────────────────
namespace AdventureGraphQL.Api.GraphQL.InputTypes;

/// <summary>
/// Input para crear un producto nuevo.
/// Ejemplo GraphQL:
///   mutation {
///     createProduct(input: {
///       name: "Widget Pro"
///       productNumber: "WP-001"
///       listPrice: 29.99
///       safetyStockLevel: 100
///       reorderPoint: 50
///       daysToManufacture: 3
///       sellStartDate: "2025-01-01"
///     }) {
///       product { productId name listPrice }
///       errors  { message code }
///     }
///   }
/// </summary>
public record CreateProductInput(
    string Name,
    string ProductNumber,
    decimal ListPrice,
    short SafetyStockLevel,
    short ReorderPoint,
    decimal StandardCost,
    int DaysToManufacture,
    DateTime SellStartDate,
    string? Color = null,
    string? Size = null,
    string? ProductLine = null,
    string? Class = null,
    string? Style = null,
    int? ProductSubcategoryID = null
);
