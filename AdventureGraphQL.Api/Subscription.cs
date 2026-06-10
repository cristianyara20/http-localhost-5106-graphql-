using HotChocolate;
using HotChocolate.Subscriptions;
using AdventureGraphQL.Api.GraphQL.Payloads;

namespace AdventureGraphQL.Api;

/// <summary>
/// Clase que contiene todas las suscripciones de GraphQL.
/// Paso 11 de la guía.
/// </summary>
public class Subscription
{
    /// <summary>
    /// Evento que se dispara en tiempo real cuando se añade un nuevo producto.
    /// </summary>
    [Subscribe]
    [Topic]
    public ProductPayload OnProductAdded([EventMessage] ProductPayload product) => product;
}
