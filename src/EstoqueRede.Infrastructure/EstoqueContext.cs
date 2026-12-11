using EstoqueRede.Domain;
using Microsoft.EntityFrameworkCore;

namespace EstoqueRede.Infrastructure;

public class EstoqueContext(DbContextOptions<EstoqueContext> options) : DbContext(options)
{
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Equipamento> Equipamentos => Set<Equipamento>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var categoria = model.Entity<Categoria>();
        categoria.ToTable("Categorias", t => t.HasCheckConstraint("CK_Categorias_EstoqueMinimo", "\"EstoqueMinimo\" >= 0"));
        categoria.Property(c => c.Nome).HasMaxLength(80).IsRequired();
        categoria.Property(c => c.Descricao).HasMaxLength(240).IsRequired();

        var equipamento = model.Entity<Equipamento>();
        equipamento.ToTable("Equipamentos", t => t.HasCheckConstraint("CK_Equipamentos_Quantidade", "\"Quantidade\" >= 0"));
        equipamento.Property(e => e.Nome).HasMaxLength(100).IsRequired();
        equipamento.Property(e => e.Fabricante).HasMaxLength(80).IsRequired();
        equipamento.HasOne(e => e.Categoria).WithMany(c => c.Equipamentos)
            .HasForeignKey(e => e.CategoriaId).OnDelete(DeleteBehavior.Restrict);
    }
}
