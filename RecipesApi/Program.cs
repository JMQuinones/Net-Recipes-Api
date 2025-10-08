using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using RecipesApi.Data;
using RecipesApi.Services;

var builder = WebApplication.CreateBuilder(args);

/*builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 1024 * 1024 * 25; 
});*/

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

string DbUrl = builder.Configuration.GetConnectionString("default") ?? throw new Exception("No DB Connection String");

builder.Services.AddDbContext<RecipesContext>(options =>
    options.UseSqlServer(DbUrl)
);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IFileStorageService, FileStorageService>();
builder.Services.AddScoped<IRecipeService, RecipeService>();
builder.Services.AddScoped<IAuthorService, AuthorService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseStaticFiles();
/*app.UseFileServer(new FileServerOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "FilesUploaded")),
    RequestPath = "/Files"

});*/

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
