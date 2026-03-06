using FluentValidation;
using Notification.Aplicacao.Contratos;
using Notification.Dominio.Enums;

namespace Notification.Aplicacao.Validacoes;

public class CriarNotificacaoValidador : AbstractValidator<CriarNotificacaoRequisicao>
{
    public CriarNotificacaoValidador()
    {
        RuleFor(x => x.Canal).IsInEnum();
        RuleFor(x => x.Destinatario).NotEmpty().MaximumLength(200);
        RuleFor(x => x.TemplateNome).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Dados).NotNull();
        RuleFor(x => x.Destinatario)
            .EmailAddress()
            .When(x => x.Canal == CanalNotificacao.Email);
    }
}
