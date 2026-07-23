using g2soir2026.Infra;
using g2soir2026.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- Port : Render (et la plupart des PaaS) fournit le port via $PORT ---
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port))
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

// --- Base de données (EF Core / SQLite) ---
builder.Services.AddDbContext<MyContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- Injection de dépendances : DAO + Services génériques ---
builder.Services.AddScoped(typeof(IDao<>), typeof(DaoImpl<>));
builder.Services.AddScoped(typeof(IServices<>), typeof(VService<>));

// --- HttpClient pour appeler l'API Anam (avatar IA) ---
builder.Services.AddHttpClient();

// --- API + Razor Pages ---
builder.Services.AddControllers();
builder.Services.AddRazorPages();

// --- Swagger / OpenAPI ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// --- Applique les migrations + le seed au démarrage (indispensable avec un disque éphémère) ---
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<MyContext>().Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseHttpsRedirection(); // en prod, le proxy (Render) termine déjà le TLS
}
else
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllers();
app.MapRazorPages();

app.Run();
