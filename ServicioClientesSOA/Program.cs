using CoreWCF;
using CoreWCF.Configuration;
using Microsoft.EntityFrameworkCore;
using ServicioClientesSOA.Data;
using ServicioClientesSOA.Services;

var builder = WebApplication.CreateBuilder(args);

// =====================================
// Entity Framework + PostgreSQL
// =====================================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// =====================================
// Registrar Servicios (IMPORTANTE!)
// =====================================
builder.Services.AddScoped<ClienteService>();
builder.Services.AddScoped<TipoProductoService>();
builder.Services.AddScoped<ProductoService>();

// =====================================
// CoreWCF (SOAP)
// =====================================
builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();

// =====================================
// CORS (Angular)
// =====================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy => policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

app.UseCors("AllowAngular");

// =====================================
// SOAP Endpoints
// =====================================
app.UseServiceModel(serviceBuilder =>
{
    // -------- CLIENTES --------
    serviceBuilder.AddService<ClienteService>();
    serviceBuilder.AddServiceEndpoint<ClienteService, IClienteService>(
        new BasicHttpBinding(),
        "/ClienteService.svc"
    );

    // -------- TIPO PRODUCTO --------
    serviceBuilder.AddService<TipoProductoService>();
    serviceBuilder.AddServiceEndpoint<TipoProductoService, ITipoProductoService>(
        new BasicHttpBinding(),
        "/TipoProductoService.svc"
    );

    // -------- PRODUCTO --------
    serviceBuilder.AddService<ProductoService>();
    serviceBuilder.AddServiceEndpoint<ProductoService, IProductoService>(
        new BasicHttpBinding(),
        "/ProductoService.svc"
    );
});

app.Run();