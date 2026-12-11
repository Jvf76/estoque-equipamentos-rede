namespace EstoqueRede.Domain;

public class Categoria
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Descricao { get; set; } = "";
    public int EstoqueMinimo { get; set; }
    public ICollection<Equipamento> Equipamentos { get; set; } = new List<Equipamento>();
}
