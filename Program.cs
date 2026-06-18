using Farmafour;
using Farmafour.Data;
using Farmafour.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Blazor Web App (modelo .NET 8+)
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Razor Pages para Error.cshtml
builder.Services.AddRazorPages();

builder.Services.AddDbContextFactory<FarmaFourContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IProveedorService, ProveedorService>();
builder.Services.AddScoped<IMedicamentoService, MedicamentoService>();
builder.Services.AddScoped<ILoteService, LoteService>();
builder.Services.AddScoped<IMovimientoService, MovimientoService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<FarmaFourContext>>();
    await using var ctx = await factory.CreateDbContextAsync();
    await ctx.Database.MigrateAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery(); // Requerido por MapRazorComponents en .NET 8+

app.MapRazorPages();  // Para Error.cshtml
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();


