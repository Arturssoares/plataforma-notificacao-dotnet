using FluentValidation;
using Notification.Aplicacao.Contratos;

namespace Notification.Aplicacao.Validacoes;

public class CriarTemplateValidador : AbstractValidator<CriarTemplateRequisicao>
{
    public CriarTemplateValidador()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Assunto).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Conteudo).NotEmpty().MaximumLength(4000);
    }
}
