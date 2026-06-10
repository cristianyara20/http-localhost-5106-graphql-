// ───────────────────────────────────────────────────────────────
// Paso 5 — Registrar servicios en Program.cs
// Configura EF Core como PooledDbContextFactory y HotChocolate
// con Query, proyecciones, filtrado y ordenamiento.
// ───────────────────────────────────────────────────────────────
using AdventureGraphQL.Api;
using AdventureGraphQL.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1) DbContext como FACTORY agrupada: cada resolver obtiene su propia
//    instancia de contexto, evitando problemas de concurrencia.
builder.Services.AddPooledDbContextFactory<AdventureWorksContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("AdventureWorks")));


// 3) Servidor GraphQL + capacidades
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()                               // Paso 6 — tipo Query
    .AddMutationType<Mutation>()                          // Paso 9 — tipo Mutation
    .AddMutationConventions()                             // <-- Habilita patrones de error en mutaciones (Paso 10)
    .AddSubscriptionType<Subscription>()                  // Paso 11 — tipo Subscription
    .AddInMemorySubscriptions()                           // <-- Soporte en memoria para eventos
    .RegisterDbContextFactory<AdventureWorksContext>()    // Paso 7 — inyección del DbContext
    .AddProjections()   // permite traducir la selección GraphQL a SELECT eficientes
    .AddFiltering()     // habilita where: { ... }
    .AddSorting();      // habilita order: { ... }

var app = builder.Build();

app.UseWebSockets();    // Requerido para transportar suscripciones en tiempo real
app.MapGraphQL();       // expone POST /graphql y el IDE Banana Cake Pop / Nitro

app.Run();