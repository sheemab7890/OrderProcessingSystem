using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Interfaces.Repositories;
using ProductService.Interfaces.Services;
using ProductService.Repositories;
using ProductService.Validators;
using Shared.Common.Extensions;
using Shared.Common.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

builder.Services.AddDbContext<ProductDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddScoped<IProductService, ProductService.Services.ProductService>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();

builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddCurrentUser(); // Gives currentUserId, Role from Api-Gateway 

var app = builder.Build();

// Configure the HTTP request pipeline.

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}

app.UseGlobalExceptionMiddleware();

//app.UseHttpsRedirection();

//app.UseAuthorization();

app.MapControllers();

app.Run();
