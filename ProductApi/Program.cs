using FluentValidation;
using Microsoft.EntityFrameworkCore;
using ProductApi.AutoMappers;
using ProductApi.DTOs.ProductoDtos;
using ProductApi.Interfaces;
using ProductApi.Middlewares;
using ProductApi.Models;
using ProductApi.Repositories;
using ProductApi.Services;
using ProductApi.SqlConfiguration;
using ProductApi.Validators;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IRepository<Producto>, ProductRepository>();
builder.Services.AddScoped<ICommonService<Producto,CreateProductDto,UpdateProductDto>, ProductService>();
builder.Services.AddScoped<IValidator<CreateProductDto>, CreateProductValidator>();
builder.Services.AddScoped<IValidator<UpdateProductDto>, UpdateProductValidator>();

var sqlConnection = builder.Configuration.GetConnectionString("SqlConnection");
builder.Services.AddDbContext<AppDbContext>(o =>
{
  o.UseNpgsql(sqlConnection);
});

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

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Registro de AutoMapper y perfiles de mapeo.
builder.Services.AddAutoMapper(cfg =>
{
  cfg.AddProfile<ProductProfile>();
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
