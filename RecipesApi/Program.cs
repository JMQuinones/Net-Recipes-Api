using Microsoft.EntityFrameworkCore;
using RecipesApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
string DbUrl = builder.Configuration.GetConnectionString("default") ?? throw new Exception("No DB Connection String");
builder.Services.AddDbContext<RecipesContext>(options =>
    options.UseSqlServer(DbUrl)
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
