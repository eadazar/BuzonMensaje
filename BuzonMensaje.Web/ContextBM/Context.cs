using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using BuzonMensaje.Web.Models;

namespace BuzonMensaje.Web.ContextBM
{
    public partial class Context : DbContext
    {
        public Context()
        {
        }

        public Context(DbContextOptions<Context> options)
            : base(options)
        {
        }

        public DbSet<ADJUNTO> ADJUNTO { get; set; }
        public DbSet<APLICACION> APLICACION { get; set; }
        public DbSet<CONTACTO> CONTACTO { get; set; }
        public DbSet<MENSAJE> MENSAJE { get; set; }
        public DbSet<MENSAJEUSUARIOCC> MENSAJEUSUARIOCC { get; set; }
        public DbSet<MENSAJEUSUARIOOCU> MENSAJEUSUARIOOCU { get; set; }
        public DbSet<MENSAJEUSUARIOPARA> MENSAJEUSUARIOPARA { get; set; }
        public DbSet<USUARIO> USUARIO { get; set; }
        public DbSet<USUARIOAPLICACION> USUARIOAPLICACION { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ADJUNTO>(entity =>
            {
                entity.HasOne(d => d.MENSAJE)
                    .WithMany(p => p.ADJUNTO)
                    .HasForeignKey(d => d.MENSAJEID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ADJUNTO_REFERENCE_MENSAJE");
            });

            modelBuilder.Entity<CONTACTO>(entity =>
            {
                entity.HasOne(d => d.USUARIOAPLICACION_CONNavigation)
                    .WithMany(p => p.CONTACTOUSUARIOAPLICACION_CONNavigation)
                    .HasForeignKey(d => d.USUARIOAPLICACION_CON)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CONTACTO_R_CONT_US_USUARIOA");

                entity.HasOne(d => d.USUARIOAPLICACION_USUNavigation)
                    .WithMany(p => p.CONTACTOUSUARIOAPLICACION_USUNavigation)
                    .HasForeignKey(d => d.USUARIOAPLICACION_USU)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CONTACTO_REF_CONT__USUARIOA");
            });

            modelBuilder.Entity<MENSAJE>(entity =>
            {
                entity.HasOne(d => d.USUARIOAPLICACION_DENavigation)
                    .WithMany(p => p.MENSAJE)
                    .HasForeignKey(d => d.USUARIOAPLICACION_DE)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MENSAJE_REFERENCE_USUARIOA");
            });

            modelBuilder.Entity<MENSAJEUSUARIOCC>(entity =>
            {
                entity.HasOne(d => d.MENSAJE)
                    .WithMany(p => p.MENSAJEUSUARIOCC)
                    .HasForeignKey(d => d.MENSAJEID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MENSAJEU_REF_CC_ME_MENSAJE");

                entity.HasOne(d => d.USUARIOAPLICACION_CCNavigation)
                    .WithMany(p => p.MENSAJEUSUARIOCC)
                    .HasForeignKey(d => d.USUARIOAPLICACION_CC)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MENSAJEU_REF_CC_US_USUARIOA");
            });

            modelBuilder.Entity<MENSAJEUSUARIOOCU>(entity =>
            {
                entity.HasOne(d => d.MENSAJE)
                    .WithMany(p => p.MENSAJEUSUARIOOCU)
                    .HasForeignKey(d => d.MENSAJEID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MENSAJEU_REF_OCU_M_MENSAJE");

                entity.HasOne(d => d.USUARIOAPLICACION_OCUNavigation)
                    .WithMany(p => p.MENSAJEUSUARIOOCU)
                    .HasForeignKey(d => d.USUARIOAPLICACION_OCU)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MENSAJEU_REF_OCU_U_USUARIOA");
            });

            modelBuilder.Entity<MENSAJEUSUARIOPARA>(entity =>
            {
                entity.HasOne(d => d.MENSAJE)
                    .WithMany(p => p.MENSAJEUSUARIOPARA)
                    .HasForeignKey(d => d.MENSAJEID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MENSAJEU_REF_PARA__MENSAJE");

                entity.HasOne(d => d.USUARIOAPLICACION_PARANavigation)
                    .WithMany(p => p.MENSAJEUSUARIOPARA)
                    .HasForeignKey(d => d.USUARIOAPLICACION_PARA)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MENSAJEU_REF_PARA__USUARIOA");
            });

            modelBuilder.Entity<USUARIO>(entity =>
            {
                entity.HasKey(e => e.ID)
                    .IsClustered(false);
            });

            modelBuilder.Entity<USUARIOAPLICACION>(entity =>
            {
                entity.HasOne(d => d.APLICACION)
                    .WithMany(p => p.USUARIOAPLICACION)
                    .HasForeignKey(d => d.APLICACIONID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_USUARIOA_REFERENCE_APLICACI");

                entity.HasOne(d => d.USUARIO)
                    .WithMany(p => p.USUARIOAPLICACION)
                    .HasForeignKey(d => d.USUARIOID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_USUARIOA_REFERENCE_USUARIO");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
