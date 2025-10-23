using EventosBackend.Application.Mapping;
using EventosBackend.Application.Services;
using EventosBackend.Application.IServices;
using EventosBackend.Infrastructure.Data;
using EventosBackend.Infrastructure.Repository;
using EventosBackend.Domain.IRepository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//Conexion a la base de datos
var dbConexion = builder.Configuration.GetConnectionString("ConexionSql");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(dbConexion)
);

//Inyecion del Repositorio y el Servicio
builder.Services.AddScoped<IEventoService, EventoService>();
builder.Services.AddScoped<IEventoRepository, EventoRepository>();

//Configuración de AutoMapper
builder.Services.AddAutoMapper(typeof(EventoProfile).Assembly);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
