using MediatR;
using Microsoft.EntityFrameworkCore;
// MediatR handlers (any handler type from Application assembly)
using MyApp.Application.Customers.Handlers;     // CreateCustomerHandler, etc.
using MyApp.Core.Interfaces;                    // ICustomerRepository, IUnitOfWork
// Infra + Core
using MyApp.Infrastructure.Data;                // AppDbContext
using MyApp.Infrastructure.Repositories;        // CustomerRepository
using MyApp.Infrastructure;                     // UnitOfWork

var builder = WebApplication.CreateBuilder(args);

// Controllers & Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=Customer.db"));

builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();


// MediatR v13: register handlers from the Application assembly
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(CreateCustomerHandler).Assembly);
});

var app = builder.Build();

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
