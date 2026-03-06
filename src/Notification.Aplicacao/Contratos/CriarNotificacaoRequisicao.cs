using Notification.Dominio.Enums;

namespace Notification.Aplicacao.Contratos;

public record CriarNotificacaoRequisicao(
    CanalNotificacao Canal,
    string Destinatario,
    string TemplateNome,
    Dictionary<string, string> Dados);
