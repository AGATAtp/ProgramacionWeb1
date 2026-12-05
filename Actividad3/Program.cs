using System.Diagnostics;
using System.Text;
using System.Xml.Linq;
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

// ============================================================================
// 1) Middleware de Monitoreo (performance/observabilidad)
// ----------------------------------------------------------------------------
// SRP: este middleware tiene UNA sola responsabilidad, medir y registrar el
// tiempo que tarda cada solicitud. No conoce controladores, EF ni reglas de
// negocio; solo envuelve el pipeline. Asi puede agregarse o quitarse sin
// afectar el resto de la aplicacion.
//
// Aporte a escalabilidad y observabilidad: en produccion se pueden recolectar
// estos tiempos (consola -> logs estructurados -> APM) para detectar cuellos de
// botella, endpoints lentos y picos de carga antes de que afecten a los
// usuarios. El encabezado X-Server-Performance permite ademas que clientes o
// balanceadores verifiquen el seguimiento sin inspeccionar la base de datos.
// ============================================================================
app.Use(async (context, next) =>
{
    var stopwatch = Stopwatch.StartNew();

    // Se anuncia la capacidad de seguimiento en la respuesta.
    context.Response.Headers["X-Server-Performance"] = "Tracking";

    await next();

    stopwatch.Stop();
    var elapsedMs = stopwatch.Elapsed.TotalMilliseconds;

    // Log simple y parseable: [MONITOR {method} {path} {elapsedMs}ms]
    Console.WriteLine(
        $"[MONITOR {context.Request.Method} {context.Request.Path} {elapsedMs:F2}ms]");
});

// ============================================================================
// 2) Middleware de Sitemap Dinamico (/sitemap.xml)
// ----------------------------------------------------------------------------
// Generar el sitemap en tiempo de ejecucion evita mantener archivos XML
// estaticos que se desactualizan cuando cambian los productos o categorias.
// El sitemap siempre refleja el estado actual de la base de datos sin
// despliegues manuales ni tareas de mantenimiento.
// ============================================================================
app.Map("/sitemap.xml", async context =>
{
    context.Response.ContentType = "application/xml";

    var baseUrl = $"{context.Request.Scheme}://{context.Request.Host}";

    // Rutas fijas y SEO-friendly siempre presentes.
    var urls = new List<string>
    {
        "/",
        "/Productos",
        "/Productos/Create",
        "/promociones-del-mes/barrio-norte"
    };

    // Se resuelve el contexto con un scope propio, tal como lo hace ASP.NET Core
    // por solicitud, para no mantener vivo el DbContext fuera de su ciclo de vida.
    try
    {
        using var scope = context.RequestServices.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TienditaContext>();

        // AsNoTracking: solo lectura, no necesitamos que EF rastree entidades.
        var categorias = await db.Categorias
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .Select(c => c.Id)
            .ToListAsync();

        var productos = await db.Productos
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .Select(p => p.Id)
            .ToListAsync();

        // Si las tablas estan vacias, los bucles no agregan nada y el sitemap
        // sigue siendo valido con las rutas fijas.
        urls.AddRange(categorias.Select(id => $"/Productos?categoria={id}"));
        urls.AddRange(productos.Select(id => $"/Productos/Edit/{id}"));
    }
    catch (Exception ex)
    {
        // Si la base no esta disponible, el sitemap no debe romperse: se
        // devuelven solo las rutas fijas.
        Console.WriteLine($"[SITEMAP] No se pudieron leer productos/categorias: {ex.Message}");
    }

    XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
    var sitemap = new XDocument(
        new XElement(ns + "urlset",
            urls.Distinct().Select(ruta =>
                new XElement(ns + "url",
                    new XElement(ns + "loc", baseUrl + ruta)))));

    var xml = sitemap.ToString();
    context.Response.ContentLength = Encoding.UTF8.GetByteCount(xml);
    await context.Response.WriteAsync(xml, Encoding.UTF8);
});

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Productos}/{action=Index}/{id?}");

app.Run();
