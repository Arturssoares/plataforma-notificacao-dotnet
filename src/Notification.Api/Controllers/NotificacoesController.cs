using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notification.Aplicacao.Contratos;
using Notification.Aplicacao.Servicos;

namespace Notification.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/notificacoes")]
public class NotificacoesController : ControllerBase
{
    private readonly NotificacoesServico _svc;
    public NotificacoesController(NotificacoesServico svc) => _svc = svc;

    [HttpPost]
    public async Task<IActionResult> Enfileirar([FromBody] CriarNotificacaoRequisicao req, CancellationToken ct)
    {
        var resp = await _svc.EnfileirarAsync(req, ct);
        return Accepted(resp);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Obter(Guid id, CancellationToken ct)
    {
        var resp = await _svc.ObterAsync(id, ct);
        return Ok(resp);
    }

    [HttpGet("dlq")]
    public async Task<IActionResult> Dlq(CancellationToken ct)
    {
        var itens = await _svc.ListarDlqAsync(ct);
        return Ok(itens);
    }

    [HttpGet("processamentos")]
    public async Task<IActionResult> Processamentos(CancellationToken ct)
    {
        var itens = await _svc.ListarRegistrosAsync(ct);
        return Ok(itens);
    }
}
