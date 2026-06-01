using Microsoft.EntityFrameworkCore;

namespace proyecto.modelo;

public class CampeonatoContext:DbContext
{
    public DbSet<Jugador> Jugadores => Set<Jugador>();
    public DbSet<Equipo> Equipos => Set<Equipo>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=Campeonato.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Jugador>()
            .HasIndex(j => new { j.EquipoId, j.Dorsal }).IsUnique();
    }
}