using System;

namespace AdventureGraphQL.Api.GraphQL.Errors;

/// <summary>
/// Excepción de dominio para cuando un producto no existe.
/// Usada en el Paso 10 de la guía.
/// </summary>
public class ProductNotFoundException : Exception
{
    public ProductNotFoundException(int id)
        : base($"No existe el producto con id {id}.") { }
}
