// ───────────────────────────────────────────────────────────────
// Paso 10 — Manejo de errores consistente
// Middleware de diagnóstico para errores GraphQL inesperados.
// Se usa HttpResultSerializer para personalizar la respuesta HTTP
// y la clase GraphQLException de HotChocolate para errores
// controlados en los resolvers.
// ───────────────────────────────────────────────────────────────
namespace AdventureGraphQL.Api.GraphQL.Errors;

/// <summary>
/// Excepción de dominio personalizada que los resolvers pueden
/// lanzar cuando una entidad no se encuentra.
/// HotChocolate la convierte automáticamente en un error GraphQL.
/// </summary>
public class NotFoundException : Exception
{
    public string Code { get; }

    public NotFoundException(string entity, object id)
        : base($"No se encontró {entity} con ID {id}.")
    {
        Code = "NOT_FOUND";
    }
}

/// <summary>
/// Excepción de validación para errores de negocio.
/// </summary>
public class ValidationException : Exception
{
    public string Code { get; }

    public ValidationException(string message, string code = "VALIDATION_ERROR")
        : base(message)
    {
        Code = code;
    }
}
