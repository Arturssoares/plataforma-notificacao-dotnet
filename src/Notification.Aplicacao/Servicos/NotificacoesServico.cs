using Notification.Aplicacao.Abstracoes;
using Notification.Aplicacao.Contratos;
using Notification.Dominio.Entidades;

namespace Notification.Aplicacao.Servicos;

public class NotificacoesServico
{
    private readonly IRepositorioNotificacoes _repo;
    private readonly IPublicadorFilas _filas;
    private readonly RenderizadorTemplateServico _renderizador;

    public NotificacoesServico(IRepositorioNotificacoes repo, IPublicadorFilas filas, RenderizadorTemplateServico renderizador)
    {
        _repo = repo;
        _filas = filas;
        _renderizador = renderizador;
    }

    public async Task<Guid> CriarTemplateAsync(CriarTemplateRequisicao req, CancellationToken ct)
    {
        var template = new TemplateMensagem
        {
            Nome = req.Nome,
            Assunto = req.Assunto,
            Conteudo = req.Conteudo
        };

        await _repo.AdicionarTemplateAsync(template, ct);
        await _repo.SalvarAsync(ct);
        return template.Id;
    }

    public Task<List<TemplateMensagem>> ListarTemplatesAsync(CancellationToken ct) =>
        _repo.ListarTemplatesAsync(ct);

    public async Task<RespostaNotificacaoDto> EnfileirarAsync(CriarNotificacaoRequisicao req, CancellationToken ct)
    {
        var template = await _repo.ObterTemplatePorNomeAsync(req.TemplateNome, ct)
                       ?? throw new KeyNotFoundException("Template não encontrado.");

        var chaveRate = $"{req.Canal}:{req.Destinatario}";
        var permitido = await _repo.PodeEnviarDentroDaJanelaAsync(chaveRate, 5, TimeSpan.FromMinutes(1), ct);
        if (!permitido)
            throw new InvalidOperationException("Rate limit excedido para este destinatário/canal.");

        var notificacao = new Notificacao
        {
            Canal = req.Canal,
            Destinatario = req.Destinatario,
            Assunto = template.Assunto,
            ConteudoFinal = _renderizador.Renderizar(template.Conteudo, req.Dados),
            ProximaTentativaEmUtc = DateTime.UtcNow
        };

        await _repo.AdicionarNotificacaoAsync(notificacao, ct);
        await _repo.AdicionarRegistroAsync(new RegistroProcessamento
        {
            NotificacaoId = notificacao.Id,
            Acao = "ENFILEIRADA",
            Detalhes = $"Canal: {notificacao.Canal}"
        }, ct);

        await _repo.SalvarAsync(ct);
        await _filas.PublicarNotificacaoAsync(notificacao.Id, ct);

        return new RespostaNotificacaoDto(notificacao.Id, notificacao.Canal, notificacao.Destinatario, notificacao.Status, notificacao.Tentativas, notificacao.CriadoEmUtc);
    }

    public async Task<RespostaNotificacaoDto> ObterAsync(Guid id, CancellationToken ct)
    {
        var n = await _repo.ObterNotificacaoAsync(id, ct) ?? throw new KeyNotFoundException("Notificação não encontrada.");
        return new RespostaNotificacaoDto(n.Id, n.Canal, n.Destinatario, n.Status, n.Tentativas, n.CriadoEmUtc);
    }

    public Task<List<Notificacao>> ListarDlqAsync(CancellationToken ct) => _repo.ListarDlqAsync(ct);
    public Task<List<RegistroProcessamento>> ListarRegistrosAsync(CancellationToken ct) => _repo.ListarRegistrosAsync(ct);
}
