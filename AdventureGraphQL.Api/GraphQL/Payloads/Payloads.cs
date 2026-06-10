// ───────────────────────────────────────────────────────────────
// Paso 10 — Manejo de errores consistente
// Payloads que envuelven el resultado + lista de errores,
// siguiendo la convención "Payload Pattern" de GraphQL.
// ───────────────────────────────────────────────────────────────
namespace AdventureGraphQL.Api.GraphQL.Payloads;

using AdventureGraphQL.Api.Data.Entities;

/// <summary>
/// Error de dominio que se devuelve al cliente dentro del payload.
/// Cada error tiene un mensaje legible y un código máquina.
/// </summary>
public record UserError(string Message, string Code);

/// <summary>
/// Payload para mutaciones de Product.
/// Siempre devuelve el producto afectado (si la operación fue exitosa)
/// y una lista de errores de validación/negocio.
/// </summary>
public class ProductPayload
{
    public Product? Product { get; }
    public IReadOnlyList<UserError>? Errors { get; }

    public ProductPayload(Product product)
    {
        Product = product;
        Errors = null;
    }

    public ProductPayload(UserError error)
    {
        Product = null;
        Errors = new[] { error };
    }

    public ProductPayload(IReadOnlyList<UserError> errors)
    {
        Product = null;
        Errors = errors;
    }
}

/// <summary>
/// Payload para mutaciones de eliminación (Delete).
/// Devuelve un booleano indicando éxito y los posibles errores.
/// </summary>
public class DeletePayload
{
    public bool Success { get; }
    public IReadOnlyList<UserError>? Errors { get; }

    public DeletePayload(bool success)
    {
        Success = success;
        Errors = null;
    }

    public DeletePayload(UserError error)
    {
        Success = false;
        Errors = new[] { error };
    }
}
