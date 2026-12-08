using Microsoft.AspNetCore.Diagnostics;

namespace Chapter.Api.Middlewares;

public sealed class TratamentoExcecoes(ILogger<TratamentoExcecoes> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception excecao, CancellationToken cancelamento)
    {
        logger.LogError(excecao, "Erro ao processar a solicitação.");
        contexto.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await contexto.Response.WriteAsJsonAsync(new
        {
            status = 500,
            mensagem = "Ocorreu um erro ao processar a solicitação. Tente novamente mais tarde."
        }, cancelamento);
        return true;
    }
}
