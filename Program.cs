using Farmafour;
using Farmafour.Data;
using Farmafour.Models;
using Farmafour.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Blazor Web App (modelo .NET 8+)
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Propaga el AuthenticationState a todos los componentes Blazor automáticamente
builder.Services.AddCascadingAuthenticationState();

// AuthenticationStateProvider revalidante para Blazor Interactive Server
// Sincroniza el estado de auth con la cookie Identity en cada intervalo
builder.Services.AddScoped<AuthenticationStateProvider,
    RevalidatingIdentityAuthenticationStateProvider>();

// Razor Pages para Error.cshtml y páginas de login/logout
builder.Services.AddRazorPages();

builder.Services.AddDbContextFactory<FarmaFourContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Para que Identity use el DbContext del factory registrado como Scoped
builder.Services.AddScoped<FarmaFourContext>(sp =>
    sp.GetRequiredService<IDbContextFactory<FarmaFourContext>>().CreateDbContext());

// ASP.NET Core Identity
builder.Services.AddIdentity<Usuario, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<FarmaFourContext>()
.AddDefaultTokenProviders();

// Redirigir al login si no está autenticado
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login";
    options.LogoutPath = "/logout";
    options.AccessDeniedPath = "/acceso-denegado";
});

builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IProveedorService, ProveedorService>();
builder.Services.AddScoped<IMedicamentoService, MedicamentoService>();
builder.Services.AddScoped<ILoteService, LoteService>();
builder.Services.AddScoped<IMovimientoService, MovimientoService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();

var app = builder.Build();

// Migrar BD y crear roles + usuario admin por defecto
using (var scope = app.Services.CreateScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<FarmaFourContext>>();
    await using var ctx = await factory.CreateDbContextAsync();
    await ctx.Database.MigrateAsync();

    // Seed de roles
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    string[] roles = ["Administrador", "Logistica", "Venta"];
    foreach (var rol in roles)
    {
        if (!await roleManager.RoleExistsAsync(rol))
            await roleManager.CreateAsync(new IdentityRole(rol));
    }

    // Seed de usuario administrador por defecto
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Usuario>>();
    const string adminEmail = "admin@farmafour.com";
    const string adminPassword = "Admin123";
    var adminExistente = await userManager.FindByEmailAsync(adminEmail);
    if (adminExistente is null)
    {
        var admin = new Usuario
        {
            UserName = adminEmail,
            Email = adminEmail,
            Nombre = "Administrador",
            EmailConfirmed = true   // Necesario para que SignInManager permita el login
        };
        var result = await userManager.CreateAsync(admin, adminPassword);
        if (result.Succeeded)
            await userManager.AddToRoleAsync(admin, "Administrador");
    }
    else if (!adminExistente.EmailConfirmed)
    {
        // Corregir usuarios existentes que quedaron sin confirmar
        adminExistente.EmailConfirmed = true;
        await userManager.UpdateAsync(adminExistente);
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery(); // Requerido por MapRazorComponents en .NET 8+

app.MapRazorPages();  // Para Error.cshtml, login y logout
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
