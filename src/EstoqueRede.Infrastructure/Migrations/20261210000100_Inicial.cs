using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

namespace EstoqueRede.Infrastructure.Migrations;

public partial class Inicial : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Categorias",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nome = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Descricao = table.Column<string>(type: "character varying(240)", maxLength: 240, nullable: false),
                EstoqueMinimo = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categorias", x => x.Id);
                table.CheckConstraint("CK_Categorias_EstoqueMinimo", "\"EstoqueMinimo\" >= 0");
            });

        migrationBuilder.CreateTable(
            name: "Equipamentos",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Fabricante = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Quantidade = table.Column<int>(type: "integer", nullable: false),
                CategoriaId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Equipamentos", x => x.Id);
                table.CheckConstraint("CK_Equipamentos_Quantidade", "\"Quantidade\" >= 0");
                table.ForeignKey("FK_Equipamentos_Categorias_CategoriaId", x => x.CategoriaId,
                    "Categorias", "Id", onDelete: ReferentialAction.Restrict);
            });
        migrationBuilder.CreateIndex("IX_Equipamentos_CategoriaId", "Equipamentos", "CategoriaId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("Equipamentos");
        migrationBuilder.DropTable("Categorias");
    }
}
