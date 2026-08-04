using Application.DependencyInjection;
using Api.Extensions;
using Catalog.API.Infrastructure.DependencyInjection;
using Catalog.API.Infrastructure.Data;
using Catalog.API.Presentation.Grpc;

var builder = WebApplication.CreateBuilder(args);

// Keep startup ordering explicit because migrations must run before background workers use outbox tables.
builder.Services.AddApplication(typeof(Program).Assembly);
builder.Services.AddCatalogInfrastructure(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddGrpc();
builder.Services.AddRuntime();
builder.Services.AddAuthentication(builder.Configuration);
builder.Services.AddSwaggerJwt("Catalog API");

var app = builder.Build();

await app.ApplyMigrationsAsync<CatalogDbContext>();

app.UseRuntime();
app.UseHttpsRedirection();
app.UseSwagger();
app.UseAuthenticationAndAuthorization();

app.MapControllers();
app.MapGrpcService<CatalogIntegrationService>();

app.Run();
