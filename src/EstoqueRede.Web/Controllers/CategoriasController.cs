using EstoqueRede.Application;
using EstoqueRede.Domain;
using EstoqueRede.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace EstoqueRede.Web.Controllers;

[AutoValidateAntiforgeryToken]
public class CategoriasController(CategoriaService service) : Controller
{
    public async Task<IActionResult> Index() => View(await service.ListarAsync());

    [HttpGet]
    public IActionResult Criar() =>
        View("Formulario", new CategoriaForm());

    [HttpPost]
    public async Task<IActionResult> Criar(CategoriaForm form)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await service.CriarAsync(form.Nome, form.Descricao, form.EstoqueMinimo!.Value);
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex) { ModelState.AddModelError("", ex.Message); }
        }
        return View("Formulario", form);
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var item = await service.BuscarAsync(id);
        var form = new CategoriaForm
        {
            Nome = item.Nome,
            Descricao = item.Descricao,
            EstoqueMinimo = item.EstoqueMinimo
        };
        return View("Formulario", form);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(int id, CategoriaForm form)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await service.AtualizarAsync(id, form.Nome, form.Descricao, form.EstoqueMinimo!.Value);
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex) { ModelState.AddModelError("", ex.Message); }
        }
        return View("Formulario", form);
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
}
