using Notification.Dominio.Entidades;

namespace Notification.Aplicacao.Abstracoes;

public interface IRepositorioNotificacoes
{
    Task AdicionarTemplateAsync(TemplateMensagem template, CancellationToken ct);
    Task<TemplateMensagem?> ObterTemplatePorNomeAsync(string nome, CancellationToken ct);
    Task<List<TemplateMensagem>> ListarTemplatesAsync(CancellationToken ct);
    Task AdicionarNotificacaoAsync(Notificacao notificacao, CancellationToken ct);
    Task<Notificacao?> ObterNotificacaoAsync(Guid id, CancellationToken ct);
    Task<List<Notificacao>> ListarDlqAsync(CancellationToken ct);
    Task AdicionarRegistroAsync(RegistroProcessamento registro, CancellationToken ct);
    Task<List<RegistroProcessamento>> ListarRegistrosAsync(CancellationToken ct);
    Task<bool> PodeEnviarDentroDaJanelaAsync(string chave, int maximo, TimeSpan janela, CancellationToken ct);
    Task SalvarAsync(CancellationToken ct);
}
