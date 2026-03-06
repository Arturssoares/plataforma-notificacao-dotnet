using Notification.Dominio.Enums;

namespace Notification.Aplicacao.Contratos;

public record RespostaNotificacaoDto(Guid Id, CanalNotificacao Canal, string Destinatario, StatusNotificacao Status, int Tentativas, DateTime CriadoEmUtc);
