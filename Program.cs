using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using TiendaVasquez.Domain.Common;
using TiendaVasquez.Infrastructure.Persistence;
using TiendaVasquez.Infrastructure.Repositories;
using TiendaVasquez.Domain.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);
builder.Services.Configure<RazorViewEngineOptions>(options =>
{
    options.ViewLocationFormats.Clear();
    options.ViewLocationFormats.Add("/Presentation/Views/{1}/{0}.cshtml");
    options.ViewLocationFormats.Add("/Presentation/Views/Shared/{0}.cshtml");
});

builder.Services.AddDbContext<ApplicationDbContext>((services, options) =>
{
    var connectionString = services.GetRequiredService<IConfiguration>()
        .GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Configura ConnectionStrings:DefaultConnection para usar la base de datos.");
    options.UseNpgsql(connectionString);
});

builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddScoped<TareaRepository>();
builder.Services.AddScoped<ITareaRepository>(services => services.GetRequiredService<TareaRepository>());
builder.Services.AddScoped<ITareaRepositoryQuery>(services => services.GetRequiredService<TareaRepository>());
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
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
