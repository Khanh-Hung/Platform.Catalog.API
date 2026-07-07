using Platform.Application.DependencyInjection;
using Platform.Api.Extensions;
using Platform.Catalog.API.Infrastructure.DependencyInjection;
using Platform.Catalog.API.Infrastructure.Data;
using Platform.Catalog.API.Presentation.Grpc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication(typeof(Program).Assembly);
builder.Services.AddCatalogInfrastructure(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddGrpc();
builder.Services.AddPlatformRuntime();
builder.Services.AddPlatformAuthentication(builder.Configuration);
builder.Services.AddPlatformSwaggerJwt("Platform Catalog API");

var app = builder.Build();

await app.ApplyMigrationsAsync<CatalogDbContext>();

app.UsePlatformRuntime();
app.UseHttpsRedirection();
app.UsePlatformSwagger();
app.UsePlatformAuthentication();

app.MapControllers();
app.MapGrpcService<CatalogIntegrationService>();

app.Run();

// Trigger CI rebuild due to Platform.Api OpenApi dependency upgrade
