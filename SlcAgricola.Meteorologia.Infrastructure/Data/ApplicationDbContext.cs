using Microsoft.EntityFrameworkCore;
using SlcAgricola.Meteorologia.Application;
using SlcAgricola.Meteorologia.Domain;

namespace SlcAgricola.Meteorologia.Infrastructure;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<RegistroInterpolado> RegistrosInterpolados => Set<RegistroInterpolado>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<RegistroInterpolado>(entity =>
        {
            entity.ToTable("RegistrosInterpolados"); 
            entity.HasKey(e => e.MapaFazendaLavouraInterpolacaoId); 
            entity.Property(e => e.Coordenada).HasColumnType("geography"); 
        });
    }
}