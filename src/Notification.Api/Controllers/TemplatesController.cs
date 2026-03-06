using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notification.Aplicacao.Contratos;
using Notification.Aplicacao.Servicos;

namespace Notification.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/templates")]
public class TemplatesController : ControllerBase
{
    private readonly NotificacoesServico _svc;
    public TemplatesController(NotificacoesServico svc) => _svc = svc;

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarTemplateRequisicao req, CancellationToken ct)
    {
        var id = await _svc.CriarTemplateAsync(req, ct);
        return CreatedAtAction(nameof(Listar), new { id }, new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct)
    {
        var itens = await _svc.ListarTemplatesAsync(ct);
        return Ok(itens);
    }
}
