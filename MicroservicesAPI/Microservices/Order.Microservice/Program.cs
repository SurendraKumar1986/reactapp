using Microsoft.OpenApi.Models;
using Order.Microservice.MongoDatabaseSetting;
using Order.Microservice.Repositories.Interface;
using Order.Microservice.Repositories.Service;

var builder = WebApplication.CreateBuilder(args);


// Bind settings from appsettings.json
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Order",
        Version = "v1",
        Description = "A simple Order Web API built with .NET 8",
        Contact = new OpenApiContact
        {
            Name = "Surendra Kumar",
            Email = "surendra.csjm@gmail.com"
        }
    });
});

// Add services to the container.

builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    //app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Order API v1");

        // 👇 This makes Swagger UI open directly at root (http://localhost:5089/)
        options.RoutePrefix = string.Empty;
    });
}

// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

app.Run();
