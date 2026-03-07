using Product.Microservice.Repositories.Interface;
using Product.Microservice.Repositories.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<Product.Microservice.Data.AppProductContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Product",
        Version = "v1",
        Description = "A simple Product Web API built with .NET 8",
        Contact = new OpenApiContact
        {
            Name = "Surendra Kumar",
            Email = "surendra.csjm@gmail.com"
        }
    });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
// Configure middleware
if (app.Environment.IsDevelopment())
{
    //app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Product API v1");

        // 👇 This makes Swagger UI open directly at root (http://localhost:5089/)
        options.RoutePrefix = string.Empty;
    });
}

app.UseAuthorization();

app.MapControllers();

app.Run();
