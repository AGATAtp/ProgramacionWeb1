using Actividad3.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Servicios MVC y OpenAPI
builder.Services.AddControllersWithViews();
builder.Services.AddOpenApi();

// Base de datos SQL Server
builder.Services.AddDbContext<TienditaContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TienditaContext")));

var app = builder.Build();

// Scalar y OpenAPI SOLO en Desarrollo (sin el signo !)
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Productos}/{action=Index}/{id?}");

app.Run();