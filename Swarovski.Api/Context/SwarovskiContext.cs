using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Swarovski.Api.Domains;

namespace Swarovski.Api.Context;

public partial class SwarovskiContext : DbContext
{
    public SwarovskiContext()
    {
    }

    public SwarovskiContext(DbContextOptions<SwarovskiContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<Produto> Produtos { get; set; }

    public virtual DbSet<ProdutoImagen> ProdutoImagens { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Categori__3214EC07BFF62506");
        });

        modelBuilder.Entity<Produto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Produtos__3214EC07D3650DC8");

            entity.HasMany(d => d.Categoria).WithMany(p => p.Produtos)
                .UsingEntity<Dictionary<string, object>>(
                    "ProdutosCategoria",
                    r => r.HasOne<Categoria>().WithMany()
                        .HasForeignKey("CategoriaId")
                        .HasConstraintName("FK_ProdutoCategorias_Categorias"),
                    l => l.HasOne<Produto>().WithMany()
                        .HasForeignKey("ProdutoId")
                        .HasConstraintName("FK_ProdutoCategorias_Produto"),
                    j =>
                    {
                        j.HasKey("ProdutoId", "CategoriaId").HasName("PK__Produtos__D3BD3CFDE914CC3D");
                        j.ToTable("ProdutosCategorias");
                    });
        });

        modelBuilder.Entity<ProdutoImagen>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ProdutoI__3214EC07DD855DD4");

            entity.HasOne(d => d.Produto).WithMany(p => p.ProdutoImagens).HasConstraintName("FK_ProdutoImagens_Bolos");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuarios__3214EC07CBFB5D22");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
