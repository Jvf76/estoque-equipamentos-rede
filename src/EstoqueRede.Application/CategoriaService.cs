using EstoqueRede.Domain;

namespace EstoqueRede.Application;

public class CategoriaService(ICategoriaRepository categorias)
{
    public Task<List<Categoria>> ListarAsync() => categorias.ListarAsync();

    public async Task<Categoria> BuscarAsync(int id) =>
        await categorias.BuscarAsync(id) ?? throw new NaoEncontradoException("Categoria não encontrada.");

    public async Task CriarAsync(string nome, string descricao, int minimo)
    {
        var categoria = new Categoria();
        Preencher(categoria, nome, descricao, minimo);
        await categorias.AdicionarAsync(categoria);
    }

    public async Task AtualizarAsync(int id, string nome, string descricao, int minimo)
    {
        var categoria = await BuscarAsync(id);
        Preencher(categoria, nome, descricao, minimo);
        await categorias.SalvarAsync();
    }

    public async Task ExcluirAsync(int id)
    {
        var categoria = await BuscarAsync(id);
        if (await categorias.PossuiEquipamentosAsync(id))
            throw new RegraNegocioException("Remova ou transfira os equipamentos vinculados antes de excluir a categoria.");
        await categorias.ExcluirAsync(categoria);
    }

    private static void Preencher(Categoria categoria, string nome, string descricao, int minimo)
    {
        Validacao.NaoNegativo(minimo, "O estoque mínimo");
        categoria.Nome = Validacao.Texto(nome, "O nome", 80);
        categoria.Descricao = Validacao.Texto(descricao, "A descrição", 240);
        categoria.EstoqueMinimo = minimo;
    }
}
