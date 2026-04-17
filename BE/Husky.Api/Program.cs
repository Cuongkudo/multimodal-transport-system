using Husky.Api.Data;
using Husky.Api.Exceptions;
using Husky.Api.Options;
using Husky.Api.Services;
using Husky.Api.Services.Strategies;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.Configure<ShippingRateOptions>(
    builder.Configuration.GetSection(ShippingRateOptions.SectionName));

builder.Services.AddDbContext<ShipmentDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ShipmentDb")));

builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
        policy.WithOrigins("http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.AddScoped<IShipmentFactory, ShipmentFactory>();
builder.Services.AddScoped<IShipmentFeeCalculator, ShipmentFeeCalculator>();
builder.Services.AddScoped<IShipmentService, ShipmentService>();
builder.Services.AddScoped<IShippingStrategyResolver, ShippingStrategyResolver>();
builder.Services.AddScoped<IShippingStrategy, RoadShippingStrategy>();
builder.Services.AddScoped<IShippingStrategy, AirShippingStrategy>();

var app = builder.Build();

app.UseExceptionHandler(exceptionHandler =>
{
    exceptionHandler.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerPathFeature>()?.Error;
        var (statusCode, title) = exception switch
        {
            DomainValidationException => (StatusCodes.Status400BadRequest, "Dữ liệu không hợp lệ"),
            EntityNotFoundException => (StatusCodes.Status404NotFound, "Không tìm thấy dữ liệu"),
            DbUpdateException => (StatusCodes.Status409Conflict, "Xung đột dữ liệu"),
            _ => (StatusCodes.Status500InternalServerError, "Lỗi hệ thống")
        };

        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(new
        {
            title,
            detail = exception?.Message,
            status = statusCode
        });
    });
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("frontend");
app.UseHttpsRedirection();
app.MapControllers();

app.Run();
