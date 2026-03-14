using AkilliDepo.API.Data;
using AkilliDepo.API.Managers;
using AkilliDepo.API.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    var conn = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Server=(localdb)\\mssqllocaldb;Database=AkilliDepoDb;Trusted_Connection=True;TrustServerCertificate=True;";
    options.UseSqlServer(conn);
});

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IWarehouseRepository, WarehouseRepository>();
builder.Services.AddScoped<IShelfRepository, ShelfRepository>();
builder.Services.AddScoped<IStockMovementRepository, StockMovementRepository>();
builder.Services.AddScoped<IStockBalanceRepository, StockBalanceRepository>();

builder.Services.AddScoped<ProductManager>();
builder.Services.AddScoped<WarehouseManager>();
builder.Services.AddScoped<ShelfManager>();
builder.Services.AddScoped<StockMovementManager>();
builder.Services.AddScoped<StockBalanceManager>();
builder.Services.AddScoped<DashboardManager>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(p =>
    {
        p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.MapControllers();

// Migration: dotnet ef database update

app.Run();
