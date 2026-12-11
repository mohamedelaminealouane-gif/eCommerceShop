using ECommerceShop.Data;
using ECommerceShop.Models;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

// Les DateTime "locales" (DateTime.Now) restent acceptées par PostgreSQL (colonnes timestamp sans fuseau)
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// Render fournit le port d'écoute dans la variable PORT
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port))
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

// Chaîne de connexion : ConnectionStrings__DefaultConnection, ou DATABASE_URL (postgresql://...)
var connectionString = DatabaseConfig.GetConnectionString(builder.Configuration)
    ?? throw new InvalidOperationException(
        "Aucune base configurée : définir ConnectionStrings__DefaultConnection ou DATABASE_URL.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Clés des cookies (connexion, panier, anti-forgery) stockées en base : la session
// reste valide quand Render met le service en veille puis le relance
builder.Services.AddDataProtection()
    .PersistKeysToDbContext<ApplicationDbContext>()
    .SetApplicationName("PowerZone");

// Identity registered once, with roles (needed by IdentitySeeder and [Authorize(Roles = "Admin")])
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
        options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

// Session : mémorise le code promo appliqué au panier
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Derrière le proxy de Render : respecter X-Forwarded-Proto/For (liens et cookies en https)
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Derrière le proxy de Render, le HTTPS est géré en amont
app.UseForwardedHeaders();
if (string.IsNullOrEmpty(port))
    app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Index}/{id?}")
    .WithStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate(); // creates the database and applies migrations if needed
    DbSeeder.Seed(db);
    await IdentitySeeder.SeedAsync(scope.ServiceProvider);
}

app.Run();
