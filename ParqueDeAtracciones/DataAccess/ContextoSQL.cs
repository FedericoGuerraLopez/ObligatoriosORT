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

        // ========================
        // EVENTO TEMATICO
        // ========================
        modelBuilder.Entity<EventoTematico>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).HasMaxLength(25).IsRequired();
            entity.Property(e => e.FechaHora).IsRequired();
            entity.Property(e => e.Aforo).IsRequired();
            entity.Property(e => e.CostoAdicional).IsRequired();

            // EventoTematico <-> Atraccion (muchos a muchos)
            entity.HasMany(e => e.Atracciones)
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
                        .HasForeignKey("EventoTematicoId")
                        .OnDelete(DeleteBehavior.Cascade));
        });

        // ========================
        // TICKET
        // ========================
        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(t => t.CodigoQR);
            entity.Property(t => t.TipoEntrada).IsRequired();
            entity.Property(t => t.FechaDeVisita).IsRequired();

            // Ticket -> EventoTematico (muchos a uno, nullable)
            entity.HasOne(t => t.EventoTematico)
                .WithMany()
                .HasForeignKey("EventoTematicoId")
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);
        });

        // ========================
        // FECHA HORA CONFIGURADA
        // ========================
        modelBuilder.Entity<FechaHoraConfigurada>(entity =>
        {
            entity.ToTable("FechaHoraConfigurada");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).ValueGeneratedNever();
            entity.Property(x => x.FechaHora).IsRequired();
            entity.Property(x => x.ActualizadoEn).IsRequired();
        });

        // ========================
        // ESTRATEGIA PUNTUACION (TPH)
        // ========================
        modelBuilder.Entity<EstrategiaPuntuacion>(b =>
        {
            b.ToTable("EstrategiaActiva");
            b.HasKey(e => e.Id);
            b.HasDiscriminator<string>("Tipo")
                .HasValue<PuntuacionPorAtraccion>("PorAtraccion")
                .HasValue<PuntuacionPorEvento>("PorEvento")
                .HasValue<PuntuacionPorCombo>("PorCombo");
        });

        // Configuración específica para PuntuacionPorEvento
        modelBuilder.Entity<PuntuacionPorEvento>(b =>
        {
            b.Property(e => e.PuntosBase)
                .HasField("_puntosBase")
                .IsRequired();

            b.Property(e => e.Multiplicador)
                .HasField("_multiplicador")
                .IsRequired();
        });

        // Configuración específica para PuntuacionPorCombo
        modelBuilder.Entity<PuntuacionPorCombo>(b =>
        {
            b.Property(e => e.PuntosBonificacion)
                .HasField("_puntosBonificacion")
                .IsRequired();

            b.Property(e => e.VentanaMinutos)
                .HasField("_ventanaMinutos")
                .IsRequired();

            b.HasMany(e => e.Atracciones)
                .WithMany()
                .UsingEntity(j => j.ToTable("PuntuacionPorComboAtracciones"));
        });

        // ========================
        // ROL (TPH)
        // ========================
        modelBuilder.Entity<Rol>(builder =>
        {
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Nombre).HasMaxLength(50).IsRequired();
            builder.HasDiscriminator<string>("Discriminator")
                .HasValue<RolVisitante>(nameof(RolVisitante))
                .HasValue<RolAdministrador>(nameof(RolAdministrador))
                .HasValue<RolOperadorDeAtracciones>(nameof(RolOperadorDeAtracciones));
        });

        // ========================
        // ROL VISITANTE (subclase)
        // ========================
        modelBuilder.Entity<RolVisitante>(entity =>
        {
            entity.Property(r => r.FechaNacimiento).IsRequired();
            entity.Property(r => r.NivelMembresia).HasMaxLength(20).IsRequired();

            // **IMPORTANTE**: Ya NO mapeamos RolVisitante -> Visita.
            // Se eliminó el HasMany(r => r.Visita) y cualquier FK "RolVisitanteId".
        });

        // ========================
        // SESION
        // ========================
        modelBuilder.Entity<Sesion>(e =>
        {
            e.HasKey(s => s.Token);
            e.Property(s => s.UsuarioId).IsRequired();
            e.Property(s => s.Token).IsRequired();

            // Sesion <-> Roles (muchos a muchos)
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
                        .OnDelete(DeleteBehavior.Cascade));
        });

        // ========================
        // USUARIO
        // ========================
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(u => u.Nfc);
            entity.Property(u => u.Nombre).HasMaxLength(10).IsRequired();
            entity.Property(u => u.Apellido).HasMaxLength(15).IsRequired();
            entity.Property(u => u.Correo).HasMaxLength(35).IsRequired();
            entity.Property(u => u.Contrasena).HasMaxLength(18).IsRequired();

            entity.HasIndex(u => u.Correo).IsUnique();

            // Usuario <-> Roles (muchos a muchos)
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

            // Usuario -> Tickets (uno a muchos)
            entity.HasMany(u => u.Tickets)
                .WithOne()
                .HasForeignKey("UsuarioId")
                .OnDelete(DeleteBehavior.Cascade);

            // Usuario -> Visitas (uno a muchos)  **NUEVO**
            entity.HasMany(u => u.Visitas)
                .WithOne()
                .HasForeignKey(v => v.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ========================
        // VISITA
        // ========================
        modelBuilder.Entity<Visita>(e =>
        {
            e.ToTable("Visitas");
            e.HasKey(v => v.Id);

            e.Property(v => v.UsuarioId).IsRequired();
            e.Property(v => v.AtraccionId).IsRequired();
            e.Property(v => v.FechaVisita).IsRequired();
            e.Property(v => v.Puntuacion).IsRequired();
            e.Property(v => v.Salio)
                .IsRequired()
                .HasDefaultValue(false);

            e.HasIndex(v => new { v.UsuarioId, v.FechaVisita });
            e.HasIndex(v => v.AtraccionId);

            // Visita -> Usuario (muchos a uno) apuntando a la colección Usuario.Visitas
            e.HasOne<Usuario>()
                .WithMany(u => u.Visitas)
                .HasForeignKey(v => v.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            // Visita -> Atraccion (muchos a uno)
            e.HasOne<Atraccion>()
                .WithMany()
                .HasForeignKey(v => v.AtraccionId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
