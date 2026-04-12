using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GymAdministracion.Models;

public partial class GymAdminContext : DbContext
{
    public GymAdminContext()
    {
    }

    public GymAdminContext(DbContextOptions<GymAdminContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Entrenadores> Entrenadores { get; set; }

    public virtual DbSet<Membresia> Membresias { get; set; }

    public virtual DbSet<Socio> Socios { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Entrenadores>(entity =>
        {
            entity.ToTable("Entrenadores");
            entity.HasKey(e => e.EntrenadorId).HasName("PK__Entrenad__D0EE8565581552CF");

            entity.HasIndex(e => e.UserId, "UQ__Entrenad__1788CC4D19B97033").IsUnique();

            entity.Property(e => e.Certificaciones).HasMaxLength(250);
            entity.Property(e => e.Especialidad).HasMaxLength(120);
            entity.Property(e => e.FechaIngreso).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Membresia>(entity =>
        {
            entity.HasKey(e => e.MembresiaId).HasName("PK__Membresi__5AE93097F7AA6321");

            entity.HasIndex(e => e.Nombre, "UQ_Membresias_Nombre").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Descripcion).HasMaxLength(300);
            entity.Property(e => e.EsRenovable).HasDefaultValue(true);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Precio).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<Socio>(entity =>
        {
            entity.HasKey(e => e.SocioId).HasName("PK__Socios__165D08BA3CEC9BE3");

            entity.HasIndex(e => e.UserId, "UQ__Socios__1788CC4D5C7B7B93").IsUnique();

            entity.Property(e => e.AlturaCm).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.EmergenciaNombre).HasMaxLength(120);
            entity.Property(e => e.EmergenciaTelefono).HasMaxLength(25);
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            entity.Property(e => e.Genero)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PesoKg).HasColumnType("decimal(6, 2)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
