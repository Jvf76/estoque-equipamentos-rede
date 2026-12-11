using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace EstoqueRede.Infrastructure.Migrations;

[DbContext(typeof(EstoqueContext))]
[Migration("20261210000100_Inicial")]
partial class Inicial
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.11")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);
        NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

        modelBuilder.Entity("EstoqueRede.Domain.Categoria", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("integer");
            NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Id"));
            b.Property<string>("Descricao").IsRequired().HasMaxLength(240).HasColumnType("character varying(240)");
            b.Property<int>("EstoqueMinimo").HasColumnType("integer");
            b.Property<string>("Nome").IsRequired().HasMaxLength(80).HasColumnType("character varying(80)");
            b.HasKey("Id");
            b.ToTable("Categorias", t => t.HasCheckConstraint("CK_Categorias_EstoqueMinimo", "\"EstoqueMinimo\" >= 0"));
        });

        modelBuilder.Entity("EstoqueRede.Domain.Equipamento", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("integer");
            NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Id"));
            b.Property<int>("CategoriaId").HasColumnType("integer");
            b.Property<string>("Fabricante").IsRequired().HasMaxLength(80).HasColumnType("character varying(80)");
            b.Property<string>("Nome").IsRequired().HasMaxLength(100).HasColumnType("character varying(100)");
            b.Property<int>("Quantidade").HasColumnType("integer");
            b.HasKey("Id");
            b.HasIndex("CategoriaId");
            b.ToTable("Equipamentos", t => t.HasCheckConstraint("CK_Equipamentos_Quantidade", "\"Quantidade\" >= 0"));
        });

        modelBuilder.Entity("EstoqueRede.Domain.Equipamento", b =>
        {
            b.HasOne("EstoqueRede.Domain.Categoria", "Categoria").WithMany("Equipamentos")
                .HasForeignKey("CategoriaId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.Navigation("Categoria");
        });
        modelBuilder.Entity("EstoqueRede.Domain.Categoria", b => b.Navigation("Equipamentos"));
    }
}
