using Microsoft.OpenApi.Models;
using ProductApi.Data;

var builder = WebApplication.CreateBuilder(args);

// API controllers (no views)
builder.Services.AddControllers();

// Swagger / OpenAPI documentation generator
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Product Management API",
        Version = "v1",
        Description = "REST API for the Product Management System (SMT Lab 10)"
    });
});

// Repository pattern (Labs 08 and 09)
builder.Services.AddScoped<IProductRepository, SqlProductRepository>();

var app = builder.Build();

// Swagger UI only in Development (not exposed in production)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();      // serves /swagger/v1/swagger.json
    app.UseSwaggerUI();    // serves the interactive page at /swagger
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();      // activates the attribute routes ([Route], [HttpGet], ...)

app.Run();