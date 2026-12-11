using EstoqueRede.Domain;

namespace EstoqueRede.Application;

public class EquipamentoService(IEquipamentoRepository equipamentos, ICategoriaRepository categorias)
{
    public Task<List<Equipamento>> ListarAsync() => equipamentos.ListarAsync();

    public async Task<Equipamento> BuscarAsync(int id) =>
        await equipamentos.BuscarAsync(id) ?? throw new NaoEncontradoException("Equipamento não encontrado.");

    public async Task<Equipamento> CriarAsync(string nome, string fabricante, int quantidade, int categoriaId)
    {
        var equipamento = new Equipamento();
        await PreencherAsync(equipamento, nome, fabricante, quantidade, categoriaId);
        await equipamentos.AdicionarAsync(equipamento);
        return equipamento;
    }

    public async Task AtualizarAsync(int id, string nome, string fabricante, int quantidade, int categoriaId)
    {
        var equipamento = await BuscarAsync(id);
        await PreencherAsync(equipamento, nome, fabricante, quantidade, categoriaId);
        await equipamentos.SalvarAsync();
    }

    public async Task ExcluirAsync(int id) => await equipamentos.ExcluirAsync(await BuscarAsync(id));

    private async Task PreencherAsync(Equipamento equipamento, string nome, string fabricante, int quantidade, int categoriaId)
    {
        Validacao.NaoNegativo(quantidade, "A quantidade");
        var categoria = await categorias.BuscarAsync(categoriaId)
            ?? throw new RegraNegocioException("Selecione uma categoria existente.");
        equipamento.Nome = Validacao.Texto(nome, "O nome", 100);
        equipamento.Fabricante = Validacao.Texto(fabricante, "O fabricante", 80);
        equipamento.Quantidade = quantidade;
        equipamento.CategoriaId = categoria.Id;
        equipamento.Categoria = categoria;
    }
}
