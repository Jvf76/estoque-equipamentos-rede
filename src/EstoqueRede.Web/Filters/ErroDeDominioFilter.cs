using EstoqueRede.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EstoqueRede.Web.Filters;

public class ErroDeDominioFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var status = context.Exception switch
        {
            NaoEncontradoException => StatusCodes.Status404NotFound,
            RegraNegocioException => StatusCodes.Status400BadRequest,
            _ => 0
        };
        if (status == 0) return;

        var erro = new ProblemDetails { Status = status, Title = context.Exception.Message };
        context.Result = new ObjectResult(erro) { StatusCode = status };
        context.ExceptionHandled = true;
    }
}
