using System.ComponentModel.DataAnnotations;
using EstoqueRede.Domain;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Text.Json.Serialization;

namespace EstoqueRede.Web.Models;

public class CategoriaForm
{
    [Required(ErrorMessage = "Informe o nome."), StringLength(80)]
    public string Nome { get; set; } = "";

    [Display(Name = "Descrição"), Required(ErrorMessage = "Informe a descrição."), StringLength(240)]
    public string Descricao { get; set; } = "";

    [Display(Name = "Estoque mínimo"), Required(ErrorMessage = "Informe o estoque mínimo.")]
    public int? EstoqueMinimo { get; set; }
}

public class EquipamentoForm
{
    [Required(ErrorMessage = "Informe o nome."), StringLength(100)]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Informe o fabricante."), StringLength(80)]
    public string Fabricante { get; set; } = "";

    [Required(ErrorMessage = "Informe a quantidade.")]
    public int? Quantidade { get; set; }

    [Display(Name = "Categoria"), Required(ErrorMessage = "Selecione uma categoria.")]
    public int? CategoriaId { get; set; }
}

public class EquipamentoViewModel : EquipamentoForm
{
    [ValidateNever, JsonIgnore]
    public SelectList? Categorias { get; set; }
}

public record EquipamentoResposta(int Id, string Nome, string Fabricante, int Quantidade, int CategoriaId, string CategoriaNome)
{
    public static EquipamentoResposta De(Equipamento e) =>
        new(e.Id, e.Nome, e.Fabricante, e.Quantidade, e.CategoriaId, e.Categoria.Nome);
}
