using FluentValidation;
using FluentValidation.AspNetCore;
using InventoryService.Data;
using InventoryService.Interfaces.Repositories;
using InventoryService.Interfaces.Services;
using InventoryService.Repositories;
using InventoryService.Validators;
using Microsoft.EntityFrameworkCore;
using Shared.Common.Extensions;
using Shared.Common.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

builder.Services.AddDbContext<InventoryDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();

builder.Services.AddScoped<IInventoryService, InventoryService.Services.InventoryService>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateInventoryValidator>();

builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddCurrentUser(); // Gives currentUserId, Role from Api-Gateway 

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

//app.UseAuthorization();
app.UseGlobalExceptionMiddleware();

app.MapControllers();

app.Run();
