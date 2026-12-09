using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Tramos.Infrastructure.Persistence.Cuentas;

/// <summary>
/// Las cuentas del panel: el usuario, el hash de su clave (nunca la clave) y su bloqueo por intentos fallidos. Las tablas
/// y el código que las usa son los de ASP.NET Core Identity: el proyecto no escribe ni el hash ni la comparación.
/// Van en la misma base que el caso, pero en su propio esquema («identidad») y con su propia tabla de migraciones,
/// para que no se mezclen con las tablas del dominio.
/// </summary>
public sealed class CuentasDbContext(DbContextOptions<CuentasDbContext> opciones) : IdentityDbContext<IdentityUser>(opciones)
{
    public const string Esquema = "identidad";

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);   // las tablas de Identity: AspNetUsers, AspNetRoles y las que las unen
        modelBuilder.HasDefaultSchema(Esquema);
    }
}
