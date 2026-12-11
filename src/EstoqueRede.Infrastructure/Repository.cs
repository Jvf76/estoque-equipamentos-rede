using EstoqueRede.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EstoqueRede.Infrastructure;

public abstract class Repository<T>(EstoqueContext context) : IRepository<T> where T : class
{
    protected DbSet<T> Entidades => context.Set<T>();
    public abstract Task<List<T>> ListarAsync();
    public abstract Task<T?> BuscarAsync(int id);

    public async Task AdicionarAsync(T entidade)
    {
        Entidades.Add(entidade);
        await SalvarAsync();
    }

    public async Task ExcluirAsync(T entidade)
    {
        Entidades.Remove(entidade);
        await SalvarAsync();
    }

    public async Task SalvarAsync()
    {
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new NaoEncontradoException("O registro foi removido. Atualize a listagem.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            throw new RegraNegocioException("A operação entra em conflito com o vínculo entre equipamento e categoria. Atualize os dados.");
        }
    }
}
