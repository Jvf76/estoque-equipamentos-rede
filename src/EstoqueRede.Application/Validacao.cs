using EstoqueRede.Domain;

namespace EstoqueRede.Application;

internal static class Validacao
{
    public static string Texto(string? valor, string campo, int limite)
    {
        var texto = valor?.Trim() ?? "";
        if (texto.Length == 0 || texto.Length > limite)
            throw new RegraNegocioException($"{campo} deve conter entre 1 e {limite} caracteres.");
        return texto;
    }

    public static void NaoNegativo(int valor, string campo)
    {
        if (valor < 0)
            throw new RegraNegocioException($"{campo} deve ser maior ou igual a zero.");
    }
}
