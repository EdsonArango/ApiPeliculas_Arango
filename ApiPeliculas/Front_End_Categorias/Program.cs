using Front_End_Categorias.Servicios;

var builder = WebApplication.CreateBuilder(args);

// Dirección del API leída de appsettings.json
var urlApi = builder.Configuration["ApiPeliculas:BaseUrl"]
    ?? throw new InvalidOperationException("Falta ApiPeliculas:BaseUrl en appsettings.json");

// Agregar HttpClient para consumir la API 
builder.Services.AddHttpClient<ICategoriaServicio, CategoriaServicio>(client =>
{
    client.BaseAddress = new Uri(urlApi);
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<ReporteServicio>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

// Vista inicial: Categoria/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Categoria}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
