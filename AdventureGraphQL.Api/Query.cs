// ───────────────────────────────────────────────────────────────
// Paso 6 — Definir el tipo Query (consultas de lectura)
// Paso 7 — Inyectar el DbContext por resolver
//
// Cada método recibe AdventureWorksContext como parámetro;
// HotChocolate lo resuelve automáticamente desde la
// PooledDbContextFactory registrada en Program.cs.
// ───────────────────────────────────────────────────────────────
using AdventureGraphQL.Api.Data;
using AdventureGraphQL.Api.Data.Entities;
using HotChocolate;
using HotChocolate.Data;

namespace AdventureGraphQL.Api;

public class Query
{
    /// <summary>
    /// Lista paginada de productos con filtrado y ordenamiento.
    /// Ejemplo GraphQL:
    ///   { products(first: 10, where: { listPrice: { gt: 100 } }) {
    ///       nodes { productId name listPrice }
    ///     }
    ///   }
    /// </summary>
    [UsePaging(MaxPageSize = 50)]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Product> GetProducts(AdventureWorksContext context)
        => context.Products;

    /// <summary>
    /// Clientes con sus órdenes (la proyección evita N+1).
    /// </summary>
    [UsePaging]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Customer> GetCustomers(AdventureWorksContext context)
        => context.Customers;

    /// <summary>
    /// Un producto por su identificador.
    /// Ejemplo: { productById(id: 680) { name listPrice color } }
    /// </summary>
    [UseProjection]
    public IQueryable<Product> GetProductById(int id, AdventureWorksContext context)
        => context.Products.Where(p => p.ProductId == id);
}