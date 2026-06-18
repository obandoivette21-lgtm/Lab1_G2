using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Lab1_G2.AccesoDatos.Contexto;
using Lab1_G2.AccesoDatos.Implementacion;
using Lab1_G2.Dominio.DTO;
using Lab1_G2.Dominio.InterfazAD;
using Lab1_G2.Dominio.InterfazLN;
using Lab1_G2.LogicaNegocio.Implementacion;

var builder = WebApplication.CreateBuilder(args);

// Configuración de base de datos
builder.Services.AddDbContext<VentasContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("VentasDB")));

// Registro de la unidad de trabajo
builder.Services.AddScoped<IUnidadTrabajoEF, UnidadTrabajoEF>();

// Registro de AutoMapper usando el perfil definido en Dominio
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<AutoMapperProfile>();
});

// Registro de servicios de Lógica de Negocio
builder.Services.AddScoped<ICategoriaLN, CategoriaLN>();
builder.Services.AddScoped<IClienteLN, ClienteLN>();
builder.Services.AddScoped<IDetallesPedidoLN, DetallesPedidoLN>();
builder.Services.AddScoped<IPedidoLN, PedidoLN>();
builder.Services.AddScoped<IProductoLN, ProductoLN>();
builder.Services.AddScoped<ISegPantallaLN, SegPantallaLN>();
builder.Services.AddScoped<ISegPerfilLN, SegPerfilLN>();
builder.Services.AddScoped<ISegPerfilXpantallaLN, SegPerfilXpantallaLN>();
builder.Services.AddScoped<ITipoCedulaLN, TipoCedulaLN>();
builder.Services.AddScoped<IUsuarioLN, UsuarioLN>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
