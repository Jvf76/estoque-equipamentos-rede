using EstoqueRede.Application;
using EstoqueRede.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace EstoqueRede.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class EquipamentosController(EquipamentoService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EquipamentoResposta>>> Listar() =>
        Ok((await service.ListarAsync()).Select(EquipamentoResposta.De));

    [HttpGet("{id:int}", Name = "EquipamentoPorId")]
    public async Task<ActionResult<EquipamentoResposta>> Buscar(int id) =>
        Ok(EquipamentoResposta.De(await service.BuscarAsync(id)));

    [HttpPost]
    public async Task<ActionResult<EquipamentoResposta>> Post(EquipamentoForm form)
    {
        var equipamento = await service.CriarAsync(form.Nome, form.Fabricante, form.Quantidade!.Value, form.CategoriaId!.Value);
        return CreatedAtRoute("EquipamentoPorId", new { id = equipamento.Id }, EquipamentoResposta.De(equipamento));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, EquipamentoForm form)
    {
        await service.AtualizarAsync(id, form.Nome, form.Fabricante, form.Quantidade!.Value, form.CategoriaId!.Value);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.ExcluirAsync(id);
        return NoContent();
    }
}
