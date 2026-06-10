// ───────────────────────────────────────────────────────────────
// Paso 8 — Definir entradas (input types)
// Record que representa los datos para ACTUALIZAR un producto.
// Solo los campos proporcionados (no-null) se actualizan.
// ───────────────────────────────────────────────────────────────
namespace AdventureGraphQL.Api.GraphQL.InputTypes;

/// <summary>
/// Input para actualizar un producto existente.
/// Los campos opcionales (nullable) permiten actualización parcial.
/// Ejemplo GraphQL:
///   mutation {
///     updateProduct(id: 680, input: {
///       listPrice: 35.99
///       color: "Red"
///     }) {
///       product { productId name listPrice color }
///       errors  { message code }
///     }
///   }
/// </summary>
public record UpdateProductInput(
    string? Name = null,
    string? ProductNumber = null,
    decimal? ListPrice = null,
    short? SafetyStockLevel = null,
    short? ReorderPoint = null,
    decimal? StandardCost = null,
    int? DaysToManufacture = null,
    DateTime? SellStartDate = null,
    string? Color = null,
    string? Size = null,
    string? ProductLine = null,
    string? Class = null,
    string? Style = null,
    int? ProductSubcategoryID = null
);
