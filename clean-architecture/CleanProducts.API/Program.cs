using CleanProducts.Application.Interfaces;
using CleanProducts.Application.Services;
using CleanProducts.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<ProductService>();

builder.Services.AddSingleton<IProductRepository, InMemoryProductRepository>();

var app = builder.Build();

app.MapControllers();
app.Run();
