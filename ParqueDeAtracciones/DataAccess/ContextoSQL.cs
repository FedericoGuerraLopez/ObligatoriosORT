using System.Diagnostics.CodeAnalysis;
using Dominio;
using Microsoft.EntityFrameworkCore;
using Ticket = Dominio.Ticket;

namespace DataAccess;

[ExcludeFromCodeCoverage]
public class ContextoSQL(DbContextOptions<ContextoSQL> options) : DbContext(options)
{
    public DbSet<Atraccion>? Atracciones { get; set; }
    public DbSet<EventoTematico> EventosTematicos { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<FechaHoraConfigurada> FechasHoraConfiguradas { get; set; } = default!;

    public DbSet<EstrategiaPuntuacion> EstrategiaActiva { get; set; } = default!;
    public DbSet<Sesion>? Sesiones { get; set; }
    public DbSet<Rol> Roles { get; set; } = default!;
    public DbSet<Usuario> Usuarios { get; set; } = default!;
    public DbSet<Visita> Visitas { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigSchema(modelBuilder);
    }

    private void ConfigSchema(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Atraccion>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).HasMaxLength(25).IsRequired();
            entity.Property(e => e.Tipo).HasMaxLength(25).IsRequired();
            entity.Property(e => e.Descripcion).HasMaxLength(100).IsRequired();
            entity.Property(e => e.EdadMinima).IsRequired();
            entity.Property(e => e.CantidadIncidencias).IsRequired();
            entity.Property(e => e.AforoActual).IsRequired();
        });

        modelBuilder.Entity<EventoTematico>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre);
            entity.Property(e => e.Nombre).HasMaxLength(25).IsRequired();
            entity.Property(e => e.FechaHora).IsRequired();
            entity.Property(e => e.Aforo).IsRequired();
            entity.Property(e => e.CostoAdicional).IsRequired();
        });
        modelBuilder.Entity<EventoTematico>()
            .HasMany(e => e.Atracciones)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "EventoTematicoAtraccion",
                right => right
                    .HasOne<Atraccion>()
                    .WithMany()
                    .HasForeignKey("AtraccionId")
                    .OnDelete(DeleteBehavior.Cascade),
                left => left
                    .HasOne<EventoTematico>()
                    .WithMany()
                    .HasForeignKey("EventoTematicoNombre")
                    .OnDelete(DeleteBehavior.Cascade));

        modelBuilder.Entity<FechaHoraConfigurada>(entity =>
        {
            entity.ToTable("FechaHoraConfigurada");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).ValueGeneratedNever();
            entity.Property(x => x.FechaHora).IsRequired();
            entity.Property(x => x.ActualizadoEn).IsRequired();
        });

        modelBuilder.Entity<EstrategiaPuntuacion>(b =>
        {
            b.ToTable("EstrategiaActiva");
            b.HasKey(e => e.Id);
            b.HasDiscriminator<string>("Tipo")
                .HasValue<PuntuacionPorAtraccion>("PorAtraccion")
                .HasValue<PuntuacionPorEvento>("PorEvento");
            b.Property<int?>("VentanaMinutos");
            b.Property<int?>("Bonus");
            b.Property<int?>("PuntosBase");
            b.Property<double?>("Multiplicador");
        });

        modelBuilder.Entity<Rol>(builder =>
        {
            builder.HasKey(r => r.Id); // Guid PK
            builder.Property(r => r.Nombre).HasMaxLength(50).IsRequired();
            builder.HasDiscriminator<string>("Discriminator")
                .HasValue<RolVisitante>(nameof(RolVisitante))
                .HasValue<RolAdministrador>(nameof(RolAdministrador))
                .HasValue<RolOperadorDeAtracciones>(nameof(RolOperadorDeAtracciones));
        });

        modelBuilder.Entity<Sesion>(e =>
        {
            e.HasKey(s => s.Token);
            e.Property(s => s.UsuarioId).IsRequired();
            e.Property(s => s.Token).IsRequired();

            e.HasMany(s => s.Roles)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>(
                    "SesionRol",
                    right => right
                        .HasOne<Rol>()
                        .WithMany()
                        .HasForeignKey("RolId")
                        .OnDelete(DeleteBehavior.Cascade),
                    left => left
                        .HasOne<Sesion>()
                        .WithMany()
                        .HasForeignKey("SesionToken")
                        .OnDelete(DeleteBehavior.Cascade)
                );
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(u => u.Nfc); // PK = Nfc (Guid)
            entity.Property(u => u.Nombre).HasMaxLength(10).IsRequired();
            entity.Property(u => u.Apellido).HasMaxLength(15).IsRequired();
            entity.Property(u => u.Correo).HasMaxLength(35).IsRequired();
            entity.Property(u => u.Contrasena).HasMaxLength(18).IsRequired();

            entity.HasIndex(u => u.Correo).IsUnique();

            // Relación muchos-a-muchos Usuario <-> Rol (TPH ya configurado)
            entity.HasMany(u => u.Roles)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>(
                    "UsuarioRol",
                    right => right
                        .HasOne<Rol>()
                        .WithMany()
                        .HasForeignKey("RolId")
                        .OnDelete(DeleteBehavior.Cascade),
                    left => left
                        .HasOne<Usuario>()
                        .WithMany()
                        .HasForeignKey("UsuarioNfc")
                        .OnDelete(DeleteBehavior.Cascade));
        });

        modelBuilder.Entity<Visita>(e =>
        {
            e.ToTable("Visitas");
            e.HasKey(v => v.Id);

            e.Property(v => v.UsuarioId).IsRequired();
            e.Property(v => v.AtraccionId).IsRequired();
            e.Property(v => v.FechaVisita).IsRequired();

            // Índices útiles
            e.HasIndex(v => new { v.UsuarioId, v.FechaVisita }); // listar por usuario/orden fecha
            e.HasIndex(v => v.AtraccionId);
            e.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(v => v.UsuarioId) // Visita.UsuarioId -> Usuario.Nfc (PK)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne<Atraccion>()
                .WithMany()
                .HasForeignKey(v => v.AtraccionId) // Visita.AtraccionId -> Atraccion.Id
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
