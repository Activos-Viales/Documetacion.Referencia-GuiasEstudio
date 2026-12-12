using Microsoft.EntityFrameworkCore;
using Anexo.Mapeos.Fila05;

namespace Anexo.Mapeos.Fallas;

/// <summary>
/// Prueba de T-N2.7.4: la jerarquía de la fila 5 (con la progresiva como objeto de valor) pedida en
/// TPT o en TPC. La guía de EF Core 11 dice que hasta la 11 «these features could not be used» con
/// TPT o TPC; acá se mide en qué paso falla con la versión fijada. No es una fila del anexo y no
/// tiene migración: el programa la corre con «falla-tpt» y crea la base con EnsureCreated.
/// </summary>
public abstract class FallaConObjetoDeValorContext : FilaContext
{
    public DbSet<Elemento> Elementos => Set<Elemento>();

    protected abstract void Estrategia(ModelBuilder modelBuilder);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        Estrategia(modelBuilder);
        modelBuilder.Entity<Elemento>().ComplexProperty(e => e.Progresiva);
        modelBuilder.Entity<Bacheo>();
        modelBuilder.Entity<SenalVertical>();
        modelBuilder.Entity<Alcantarilla>();
        modelBuilder.Entity<Inspeccion>().HasOne(i => i.Elemento).WithMany(e => e.Inspecciones).HasForeignKey(i => i.ElementoId);
    }
}

public class FallaTptConObjetoDeValorContext : FallaConObjetoDeValorContext
{
    public override string Caso => "Falla: TPT con un objeto de valor (ComplexProperty)";
    protected override void Estrategia(ModelBuilder modelBuilder) => modelBuilder.Entity<Elemento>().UseTptMappingStrategy();
}

public class FallaTpcConObjetoDeValorContext : FallaConObjetoDeValorContext
{
    public override string Caso => "Falla: TPC con un objeto de valor (ComplexProperty)";
    protected override void Estrategia(ModelBuilder modelBuilder) => modelBuilder.Entity<Elemento>().UseTpcMappingStrategy();
}
