using HotelWebApi.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<GuestDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("dbhb")));
builder.Services.AddControllers();
// ✅ Add Swagger services
builder.Services.AddEndpointsApiExplorer(); // Required for minimal API and Swagger
builder.Services.AddSwaggerGen();           // Generates Swagger UI

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // ✅ Enable Swagger middleware
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();