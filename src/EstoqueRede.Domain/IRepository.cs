namespace EstoqueRede.Domain;

public interface IRepository<T> where T : class
{
    Task<List<T>> ListarAsync();
    Task<T?> BuscarAsync(int id);
    Task AdicionarAsync(T entidade);
    Task SalvarAsync();
    Task ExcluirAsync(T entidade);
}

public interface ICategoriaRepository : IRepository<Categoria>
{
    Task<bool> PossuiEquipamentosAsync(int id);
}

public interface IEquipamentoRepository : IRepository<Equipamento>
{
}
