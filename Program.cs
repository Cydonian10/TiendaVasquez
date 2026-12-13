using System.Security.Claims;
using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using TiendaVasquez.Domain.Common;
using TiendaVasquez.Domain.Repository;
using TiendaVasquez.Infrastructure.Persistence;
using TiendaVasquez.Infrastructure.Persistence.Seeders;
using TiendaVasquez.Infrastructure.Repositories;
using TiendaVasquez.Infrastructure.Realtime;
using TiendaVasquez.Presentation.Pdf;
using TiendaVasquez.Infrastructure.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true
);
builder.Services.Configure<RazorViewEngineOptions>(options =>
{
    options.ViewLocationFormats.Clear();
    options.ViewLocationFormats.Add("/Presentation/Views/{1}/{0}.cshtml");
    options.ViewLocationFormats.Add("/Presentation/Views/Shared/{0}.cshtml");
});

builder.Services.AddDbContext<ApplicationDbContext>(
    (services, options) =>
    {
        var connectionString = services
            .GetRequiredService<IConfiguration>()
            .GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Configura ConnectionStrings:DefaultConnection para usar la base de datos."
            );
        options.UseNpgsql(connectionString);
        options.UseSeeding((_, _) =>
            SeedIdentityAsync(services).GetAwaiter().GetResult()
        );
        options.UseAsyncSeeding(async (_, _, _) =>
            await SeedIdentityAsync(services)
        );
    }
);

builder
    .Services.AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Home";
    options.AccessDeniedPath = "/Home/AccesoDenegado";
    options.Events.OnValidatePrincipal = async context =>
    {
        await SecurityStampValidator.ValidatePrincipalAsync(context);
        var id = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (
            id is not null
            && !await context
                .HttpContext.RequestServices.GetRequiredService<IUsuarioRepository>()
                .EstaActivoAsync(id, context.HttpContext.RequestAborted)
        )
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
        }
    };
});

builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.Configure<CloudinaryOpciones>(builder.Configuration.GetSection("CloudinarySettings"));
builder.Services.AddHttpClient<IAlmacenImagenes, CloudinaryImagenes>(cliente =>
{
    cliente.BaseAddress = new Uri("https://api.cloudinary.com");
    cliente.Timeout = TimeSpan.FromSeconds(20);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
builder.Services.AddScoped<ITiendaRepository, TiendaRepository>();
builder.Services.AddScoped<IVentaRepository, VentaRepository>();
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddSignalR();
builder.Services.AddHealthChecks();
builder.Services.AddSingleton<IAlertasStock, AlertasStockSignalR>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<TicketVentaPdf>();
builder.Services.AddScoped<IMarcaRepository, MarcaRepository>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IUnidadMedidaRepository, UnidadMedidaRepository>();
builder.Services.AddScoped<TareaRepository>();
builder.Services.AddScoped<ITareaRepository>(services =>
    services.GetRequiredService<TareaRepository>()
);
builder.Services.AddScoped<ITareaRepositoryQuery>(services =>
    services.GetRequiredService<TareaRepository>()
);
builder.Services.AddCasosDeUso();
var mappingConfig = new TypeAdapterConfig();
mappingConfig.Scan(typeof(Program).Assembly);
builder.Services.AddSingleton(mappingConfig);

var app = builder.Build();

var forwardedHeaders = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto,
};
var redProxy = app.Configuration["Proxy:RedConfiable"];
if (!string.IsNullOrWhiteSpace(redProxy))
{
    if (!System.Net.IPNetwork.TryParse(redProxy, out var red) || red.PrefixLength == 0)
        throw new InvalidOperationException("Configura Proxy:RedConfiable con la dirección o subred del proxy en formato CIDR.");

    forwardedHeaders.KnownIPNetworks.Add(red);
}
app.UseForwardedHeaders(forwardedHeaders);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapHealthChecks("/healthz");
app.MapHub<StockHub>("/hubs/stock", opciones => opciones.CloseOnAuthenticationExpiration = true);
app.MapControllerRoute(name: "default", pattern: "{controller=Tienda}/{action=Index}/{id?}")
    .WithStaticAssets();

if (
    app.Environment.IsDevelopment()
    || app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup")
)
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
    if (app.Environment.IsDevelopment())
        await CatalogoSeeder.SeedAsync(db, scope.ServiceProvider.GetRequiredService<IProductoRepository>());
}

app.Run();


static async Task SeedIdentityAsync(IServiceProvider services)
{
    var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
    await RolSeeder.SeedAsync(roles);
    var config = services.GetRequiredService<IConfiguration>();
    var users = services.GetRequiredService<UserManager<IdentityUser>>();
    await UsuarioSeeder.SeedAsync(users, config["UserAdmin:AdminUser"], config["UserAdmin:AdminPassword"]);
}
