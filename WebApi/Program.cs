using Aplication.Mapping;
using Aplication.UseCases;
using Aplication.UseCases.BibliotecaServices;
using Domain.Interfaces;
using Infraestructure.Data;
using Infraestructure.Repositorios;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        {
            policy
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
});

// ConnectionSettings
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("Infraestructure")));

//AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
//Repositorios
builder.Services.AddScoped<IAutor, AutorRepositorio>();
builder.Services.AddScoped<ILibro, LibroRepositorio>();
builder.Services.AddScoped<IBiblioteca, BibliotecaRepositorio>();
//Casos de uso
builder.Services.AddScoped<CrearAutor>();
builder.Services.AddScoped<CrearLibro>();
//BIBLIOTECA
builder.Services.AddScoped<CrearBiblioteca>();
builder.Services.AddScoped<EditarBiblioteca>();
builder.Services.AddScoped<EliminarBiblioteca>();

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
//CORS
app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
