namespace Notification.Aplicacao.Abstracoes;

public interface IPublicadorFilas
{
    Task PublicarNotificacaoAsync(Guid notificacaoId, CancellationToken ct);
}
