using InfoTrackAssignment.Data;
using InfoTrackAssignment.Interfaces;
using InfoTrackAssignment.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//googled
builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorClient", policy =>
        policy.WithOrigins("https://localhost:7106")
              .AllowAnyMethod()
              .AllowAnyHeader());
});

builder.Services.AddHttpClient();
builder.Services.AddScoped<IScrapeService,ScrapeService>();

builder.Services.AddDbContext<MyContext>(options =>
    options.UseInMemoryDatabase("ITDb"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//googled
app.UseCors("BlazorClient");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
