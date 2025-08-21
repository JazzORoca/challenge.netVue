using ESUR.Datos.EFScafolding;      // ESURContext
using ESUR.Datos.Interfaces;
using ESUR.Datos.Implementacion;     // DatosGenerico si lo dejaste en este namespace
using ESUR.Servicios.Implementaciones;
using ESUR.Servicios.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Controllers + JSON
builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        o.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddCors(p => p.AddDefaultPolicy(policy =>
    policy.WithOrigins("http://localhost:5173")
          .AllowAnyHeader()
          .AllowAnyMethod()));

// EF Core (SQL Server) con ESURContext
builder.Services.AddDbContext<ESURContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// DI
builder.Services.AddScoped<DbContext, ESURContext>();   // inyecta ESURContext como DbContext
builder.Services.AddScoped<IDatosGenerico, DatosGenerico>();
builder.Services.AddScoped<IServicioGenerico, ServicioGenerico>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors();
app.MapControllers();
app.Run();
