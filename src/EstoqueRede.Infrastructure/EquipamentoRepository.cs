using EstoqueRede.Domain;
using Microsoft.EntityFrameworkCore;

namespace EstoqueRede.Infrastructure;

public class EquipamentoRepository(EstoqueContext context) : Repository<Equipamento>(context), IEquipamentoRepository
{
    public override Task<List<Equipamento>> ListarAsync() =>
        Entidades.AsNoTracking().Include(e => e.Categoria)
            .OrderBy(e => e.Nome).ThenBy(e => e.Id).ToListAsync();

    public override Task<Equipamento?> BuscarAsync(int id) =>
        Entidades.Include(e => e.Categoria).SingleOrDefaultAsync(e => e.Id == id);
}
