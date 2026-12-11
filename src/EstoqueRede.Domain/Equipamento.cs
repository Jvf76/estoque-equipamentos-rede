namespace EstoqueRede.Domain;

public class Equipamento
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Fabricante { get; set; } = "";
    public int Quantidade { get; set; }
    public int CategoriaId { get; set; }
    public Categoria Categoria { get; set; } = null!;
}
