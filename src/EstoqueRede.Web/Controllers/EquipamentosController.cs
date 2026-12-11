using EstoqueRede.Application;
using EstoqueRede.Domain;
using EstoqueRede.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EstoqueRede.Web.Controllers;

[AutoValidateAntiforgeryToken]
public class EquipamentosController(EquipamentoService service, CategoriaService categorias) : Controller
{
    public async Task<IActionResult> Index() => View(await service.ListarAsync());

    [HttpGet]
    public async Task<IActionResult> Criar() =>
        await FormularioAsync(new EquipamentoViewModel());

    [HttpPost]
    public async Task<IActionResult> Criar(EquipamentoViewModel form)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await service.CriarAsync(form.Nome, form.Fabricante, form.Quantidade!.Value, form.CategoriaId!.Value);
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex) { ModelState.AddModelError("", ex.Message); }
        }
        return await FormularioAsync(form);
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var item = await service.BuscarAsync(id);
        var form = new EquipamentoViewModel
        {
            Nome = item.Nome,
            Fabricante = item.Fabricante,
            Quantidade = item.Quantidade,
            CategoriaId = item.CategoriaId
        };
        return await FormularioAsync(form);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(int id, EquipamentoViewModel form)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await service.AtualizarAsync(id, form.Nome, form.Fabricante, form.Quantidade!.Value, form.CategoriaId!.Value);
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex) { ModelState.AddModelError("", ex.Message); }
        }
        return await FormularioAsync(form);
    }

    [HttpGet]
    public async Task<IActionResult> Excluir(int id) => View(await service.BuscarAsync(id));

    [HttpPost, ActionName("Excluir")]
    public async Task<IActionResult> ConfirmarExclusao(int id)
    {
        var item = await service.BuscarAsync(id);
        try
        {
            await service.ExcluirAsync(id);
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View("Excluir", item);
        }
    }

    private async Task<IActionResult> FormularioAsync(EquipamentoViewModel form)
    {
        form.Categorias = new SelectList(await categorias.ListarAsync(), "Id", "Nome", form.CategoriaId);
        return View("Formulario", form);
    }
}
