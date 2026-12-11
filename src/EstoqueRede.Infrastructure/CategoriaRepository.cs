using EstoqueRede.Domain;
using Microsoft.EntityFrameworkCore;

namespace EstoqueRede.Infrastructure;

public class CategoriaRepository(EstoqueContext context) : Repository<Categoria>(context), ICategoriaRepository
{
    public override Task<List<Categoria>> ListarAsync() =>
        Entidades.AsNoTracking().OrderBy(c => c.Nome).ThenBy(c => c.Id).ToListAsync();

    public override Task<Categoria?> BuscarAsync(int id) =>
        Entidades.SingleOrDefaultAsync(c => c.Id == id);

    public Task<bool> PossuiEquipamentosAsync(int id) =>
        Entidades.AnyAsync(c => c.Id == id && c.Equipamentos.Any());
}
