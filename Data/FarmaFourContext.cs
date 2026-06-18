using Farmafour.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Farmafour.Data;

public class FarmaFourContext : IdentityDbContext<Usuario>
{
    public FarmaFourContext(DbContextOptions<FarmaFourContext> options) : base(options) { }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<Medicamento> Medicamentos => Set<Medicamento>();
    public DbSet<Lote> Lotes => Set<Lote>();
    public DbSet<Movimiento> Movimientos => Set<Movimiento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Evita rutas de cascada múltiples hacia Movimientos:
        // Ruta 1: Medicamento → Movimiento
        // Ruta 2: Medicamento → Lote → Movimiento
        modelBuilder.Entity<Movimiento>()
            .HasOne(m => m.Medicamento)
            .WithMany(m => m.Movimientos)
            .HasForeignKey(m => m.MedicamentoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Movimiento>()
            .HasOne(m => m.Lote)
            .WithMany(l => l.Movimientos)
            .HasForeignKey(m => m.LoteId)
            .OnDelete(DeleteBehavior.Restrict);

        // Evita ruta de cascada: Proveedor → Lote → Movimiento
        modelBuilder.Entity<Lote>()
            .HasOne(l => l.Proveedor)
            .WithMany(p => p.Lotes)
            .HasForeignKey(l => l.ProveedorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nombre = "Analgésicos", Descripcion = "Medicamentos para aliviar el dolor" },
            new Categoria { Id = 2, Nombre = "Antibióticos", Descripcion = "Medicamentos antibacterianos de prescripción" },
            new Categoria { Id = 3, Nombre = "Antiinflamatorios", Descripcion = "Medicamentos para reducir la inflamación" },
            new Categoria { Id = 4, Nombre = "Antihistamínicos", Descripcion = "Medicamentos para el tratamiento de alergias" },
            new Categoria { Id = 5, Nombre = "Antihipertensivos", Descripcion = "Medicamentos para la presión arterial alta" },
            new Categoria { Id = 6, Nombre = "Antidiabéticos", Descripcion = "Medicamentos para el control de la glucosa" },
            new Categoria { Id = 7, Nombre = "Vitaminas y Suplementos", Descripcion = "Vitaminas, minerales y suplementos nutricionales" },
            new Categoria { Id = 8, Nombre = "Dermatológicos", Descripcion = "Medicamentos y cremas para la piel" },
            new Categoria { Id = 9, Nombre = "Oftalmológicos", Descripcion = "Gotas y medicamentos para los ojos" },
            new Categoria { Id = 10, Nombre = "Otros", Descripcion = "Otras categorías de medicamentos" }
        );
    }
}
