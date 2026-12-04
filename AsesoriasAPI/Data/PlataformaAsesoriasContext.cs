using System;
using System.Collections.Generic;
using AsesoriasAPI.Entities;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace AsesoriasAPI.Data;

public partial class PlataformaAsesoriasContext : DbContext
{
    public PlataformaAsesoriasContext()
    {
    }

    public PlataformaAsesoriasContext(DbContextOptions<PlataformaAsesoriasContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Alumno> Alumno { get; set; }

    public virtual DbSet<Asesoria> Asesoria { get; set; }

    public virtual DbSet<Materia> Materia { get; set; }

    public virtual DbSet<Refreshtoken> Refreshtoken { get; set; }

    public virtual DbSet<Solicitud> Solicitud { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseMySql("server=localhost;database=PlataformaAsesorias;user=root;password=root", Microsoft.EntityFrameworkCore.ServerVersion.Parse("9.6.0-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Alumno>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("alumno");

            entity.HasIndex(e => e.CorreoInst, "CorreoInst").IsUnique();

            entity.HasIndex(e => e.Matricula, "Matricula").IsUnique();

            entity.Property(e => e.CorreoInst).HasMaxLength(120);
            entity.Property(e => e.Matricula).HasMaxLength(20);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
        });

        modelBuilder.Entity<Asesoria>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("asesoria");

            entity.HasIndex(e => e.AlumnoId, "AlumnoId");

            entity.HasIndex(e => e.MateriaId, "MateriaId");

            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Estado)
                .HasDefaultValueSql("'Publicada'")
                .HasColumnType("enum('Publicada','Llena','Realizada','Cancelada')");
            entity.Property(e => e.FechaHoraFin).HasColumnType("datetime");
            entity.Property(e => e.FechaHoraInicio).HasColumnType("datetime");
            entity.Property(e => e.Lugar).HasMaxLength(150);

            entity.HasOne(d => d.Alumno).WithMany(p => p.Asesoria)
                .HasForeignKey(d => d.AlumnoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("asesoria_ibfk_1");

            entity.HasOne(d => d.Materia).WithMany(p => p.Asesoria)
                .HasForeignKey(d => d.MateriaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("asesoria_ibfk_2");
        });

        modelBuilder.Entity<Materia>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("materia");

            entity.HasIndex(e => e.Clave, "Clave").IsUnique();

            entity.Property(e => e.Clave).HasMaxLength(20);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<Refreshtoken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("refreshtoken");

            entity.HasIndex(e => e.AlumnoId, "AlumnoId");

            entity.HasIndex(e => e.Token, "Token").IsUnique();

            entity.Property(e => e.FechaExpiracion).HasColumnType("datetime");

            entity.HasOne(d => d.Alumno).WithMany(p => p.Refreshtoken)
                .HasForeignKey(d => d.AlumnoId)
                .HasConstraintName("refreshtoken_ibfk_1");
        });

        modelBuilder.Entity<Solicitud>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("solicitud");

            entity.HasIndex(e => e.AlumnoSoli, "AlumnoSoli");

            entity.HasIndex(e => e.AsesoriaId, "AsesoriaId");

            entity.Property(e => e.Estado)
                .HasDefaultValueSql("'Pendiente'")
                .HasColumnType("enum('Pendiente','Aceptada','Rechazada','Cancelada')");
            entity.Property(e => e.FechaSolicitud)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.AlumnoSoliNavigation).WithMany(p => p.Solicitud)
                .HasForeignKey(d => d.AlumnoSoli)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("solicitud_ibfk_2");

            entity.HasOne(d => d.Asesoria).WithMany(p => p.Solicitud)
                .HasForeignKey(d => d.AsesoriaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("solicitud_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
