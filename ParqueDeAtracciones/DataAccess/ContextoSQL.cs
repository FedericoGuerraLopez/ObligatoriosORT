using System.Diagnostics.CodeAnalysis;
using Dominio;
using EstrategiaPorAtraccion;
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
    public DbSet<PuntuacionHistorial> PuntuacionHistorial { get; set; } = null!;
    public DbSet<Recompensa> Recompensas { get; set; } = null!;

    public DbSet<Canje> Canjes { get; set; } = null!;

    public DbSet<Incidencia> Incidencias { get; set; }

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
            entity.Property(e => e.CapacidadMaxima).IsRequired();
            entity.Property(e => e.AforoActual).IsRequired();

            entity.HasMany(a => a.Incidencias)
                .WithOne()
                .HasForeignKey(i => i.AtraccionId)
                .OnDelete(DeleteBehavior.Cascade);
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

        modelBuilder.Entity<PuntuacionPorEvento>(b =>
        {
            b.Property(e => e.PuntosBase).HasField("_puntosBase").IsRequired();
            b.Property(e => e.Multiplicador).HasField("_multiplicador").IsRequired();
        });

        modelBuilder.Entity<PuntuacionPorCombo>(b =>
        {
            b.Property(e => e.PuntosBonificacion).HasField("_puntosBonificacion").IsRequired();
            b.Property(e => e.VentanaMinutos).HasField("_ventanaMinutos").IsRequired();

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
            entity.Property(r => r.Puntuacion).IsRequired().HasDefaultValue(0);
        });

        // ========================
        // SESION
        // ========================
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
                        .OnDelete(DeleteBehavior.Cascade));
        });

        // ========================
        // USUARIO
        // ========================
        modelBuilder.Entity<Usuario>(entity =>
        {
            // Ojo: tu modelo usa Nfc como PK
            entity.HasKey(u => u.Nfc);
            entity.Property(u => u.Nombre).HasMaxLength(10).IsRequired();
            entity.Property(u => u.Apellido).HasMaxLength(15).IsRequired();
            entity.Property(u => u.Correo).HasMaxLength(35).IsRequired();
            entity.Property(u => u.Contrasena).HasMaxLength(18).IsRequired();

            entity.HasIndex(u => u.Correo).IsUnique();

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

            entity.HasMany(u => u.Tickets)
                .WithOne()
                .HasForeignKey("UsuarioId")
                .OnDelete(DeleteBehavior.Cascade);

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
            e.Property(v => v.Salio).IsRequired().HasDefaultValue(false);

            e.HasIndex(v => new { v.UsuarioId, v.FechaVisita });
            e.HasIndex(v => v.AtraccionId);

            e.HasOne<Usuario>()
                .WithMany(u => u.Visitas)
                .HasForeignKey(v => v.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne<Atraccion>()
                .WithMany()
                .HasForeignKey(v => v.AtraccionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ========================
        // RECOMPENSA
        // ========================
        modelBuilder.Entity<Recompensa>(e =>
        {
            e.ToTable("Recompensas");
            e.HasKey(r => r.Id);

            e.Property(r => r.Nombre).HasMaxLength(50).IsRequired();
            e.Property(r => r.Descripcion).HasMaxLength(200).IsRequired();
            e.Property(r => r.CostoPuntos).IsRequired();
            e.Property(r => r.CantidadDisponible).IsRequired();
            e.Property(r => r.NivelMembresiaRequerido).HasMaxLength(20).IsRequired(false);

            e.HasIndex(r => r.Nombre).IsUnique();
        });

        // ========================
        // CANJE
        // ========================
        modelBuilder.Entity<Canje>(e =>
        {
            e.ToTable("Canjes");
            e.HasKey(c => c.Id);

            e.Property(c => c.UsuarioId).IsRequired();
            e.Property(c => c.RecompensaId).IsRequired();
            e.Property(c => c.Fecha).IsRequired();
            e.Property(c => c.PuntosDebitados).IsRequired();

            e.HasIndex(c => new { c.UsuarioId, c.Fecha });

            // FK -> Usuario (no tenemos navegación explícita, pero creamos FK)
            e.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            // FK -> Recompensa
            e.HasOne<Recompensa>()
                .WithMany()
                .HasForeignKey(c => c.RecompensaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ========================
        // PUNTUACION HISTORIAL
        // ========================
        modelBuilder.Entity<PuntuacionHistorial>(e =>
        {
            e.ToTable("PuntuacionHistorial");
            e.HasKey(p => p.Id);

            e.Property(p => p.UsuarioId).IsRequired();
            e.Property(p => p.FechaHora).IsRequired();
            e.Property(p => p.Origen).HasMaxLength(30).IsRequired();
            e.Property(p => p.Detalle).HasMaxLength(100).IsRequired();
            e.Property(p => p.Puntos).IsRequired();
            e.Property(p => p.EstrategiaNombre).HasMaxLength(30).IsRequired();

            e.HasIndex(p => p.UsuarioId);
            e.HasIndex(p => new { p.UsuarioId, p.FechaHora });

            e.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ========================
        // INCIDENCIA
        // ========================
        modelBuilder.Entity<Incidencia>(e =>
        {
            e.HasKey(i => i.Id);
            e.Property(i => i.Nombre).HasMaxLength(50).IsRequired();
            e.Property(i => i.Descripcion).HasMaxLength(200).IsRequired();
            e.Property(i => i.Duracion).IsRequired();
            e.Property(i => i.FechaHoraInicio).IsRequired();
            e.Property(i => i.AtraccionId).IsRequired();

            e.HasIndex(i => i.AtraccionId);
            e.HasIndex(i => new { i.AtraccionId, i.FechaHoraInicio });

            // Relación con Atraccion
            e.HasOne<Atraccion>()
                .WithMany()
                .HasForeignKey(i => i.AtraccionId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
