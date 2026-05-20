using Microsoft.EntityFrameworkCore;
using TestAltamira.Models;

namespace TestAltamira.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Aplicacion> Aplicaciones { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Ticket> Tickets { get; set; }

        public DbSet<TicketComentario> TicketComentarios { get; set; }

        public DbSet<TicketHistorial> TicketHistoriales { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.UsuarioCreador)
                .WithMany(u => u.TicketsCreados)
                .HasForeignKey(t => t.IdUsuarioCreador)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.UsuarioAsignado)
                .WithMany(u => u.TicketsAsignados)
                .HasForeignKey(t => t.IdUsuarioAsignado)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TicketComentario>()
                .HasOne(c => c.Usuario)
                .WithMany(u => u.Comentarios)
                .HasForeignKey(c => c.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Usuario>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_cat_usuario_rol",
                        "rol IN ('USUARIO', 'TECNICO')"
                    );
                });

            modelBuilder.Entity<Ticket>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_trx_ticket_tipo",
                        "tipo IN ('INCIDENTE', 'SOLICITUD')"
                    );

                    t.HasCheckConstraint(
                        "CK_trx_ticket_prioridad",
                        "prioridad IN ('BAJA', 'MEDIA', 'ALTA', 'CRITICA')"
                    );

                    t.HasCheckConstraint(
                        "CK_trx_ticket_estado",
                        "estado IN ('ABIERTO', 'EN_PROGRESO', 'RESUELTO', 'CERRADO')"
                    );
                });



            // Índices Ticket
            modelBuilder.Entity<Ticket>()
                .HasIndex(t => t.Estado)
                .HasDatabaseName("IX_trx_ticket_estado");

            modelBuilder.Entity<Ticket>()
                .HasIndex(t => t.Prioridad)
                .HasDatabaseName("IX_trx_ticket_prioridad");

            modelBuilder.Entity<Ticket>()
                .HasIndex(t => t.IdAplicacion)
                .HasDatabaseName("IX_trx_ticket_id_aplicacion");

            modelBuilder.Entity<Ticket>()
                .HasIndex(t => t.FechaCreado)
                .HasDatabaseName("IX_trx_ticket_fecha_creado");

            modelBuilder.Entity<Ticket>()
                .HasIndex(t => t.IdUsuarioCreador)
                .HasDatabaseName("IX_trx_ticket_id_usuario_creador");

            modelBuilder.Entity<Ticket>()
                .HasIndex(t => t.IdUsuarioAsignado)
                .HasDatabaseName("IX_trx_ticket_id_usuario_asignado");


            // Índices TicketComentario
            modelBuilder.Entity<TicketComentario>()
                .HasIndex(tc => tc.IdTicket)
                .HasDatabaseName("IX_trx_ticket_comentario_id_ticket");

            modelBuilder.Entity<TicketComentario>()
                .HasIndex(tc => tc.FechaCreado)
                .HasDatabaseName("IX_trx_ticket_comentario_fecha_creado");


            // Índices TicketHistorial
            modelBuilder.Entity<TicketHistorial>()
                .HasIndex(th => th.IdTicket)
                .HasDatabaseName("IX_trx_ticket_historial_id_ticket");

            modelBuilder.Entity<TicketHistorial>()
                .HasIndex(th => th.FechaCreado)
                .HasDatabaseName("IX_trx_ticket_historial_fecha_creado");
        }
    }
}
