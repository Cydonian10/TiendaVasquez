using System.Security.Claims;
using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using TiendaVasquez.Domain.Common;
using TiendaVasquez.Domain.Repository;
using TiendaVasquez.Infrastructure.Persistence;
using TiendaVasquez.Infrastructure.Repositories;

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
    options.LoginPath = "/";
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
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}")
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
    {
        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "ADMIN", "CLIENTE" })
            if (!await roles.RoleExistsAsync(role))
            {
                var created = await roles.CreateAsync(new IdentityRole(role));
                if (!created.Succeeded)
                    throw new InvalidOperationException(
                        string.Join("; ", created.Errors.Select(e => e.Description))
                    );
            }
        const string email = "admin@tiendavasquez.local";
        const string password = "TiendaVasquez2026!";

        if (await users.FindByEmailAsync(email) is null)
        {
            var user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
            };
            var result = await users.CreateAsync(user, password);
            if (!result.Succeeded)
                throw new InvalidOperationException(
                    string.Join("; ", result.Errors.Select(error => error.Description))
                );
        }
        var admin = await users.FindByEmailAsync(email);
        if (admin is not null && !await users.IsInRoleAsync(admin, "ADMIN"))
        {
            var assigned = await users.AddToRoleAsync(admin, "ADMIN");
            if (!assigned.Succeeded)
                throw new InvalidOperationException(
                    string.Join("; ", assigned.Errors.Select(e => e.Description))
                );
        }
    }
}

app.Run();
