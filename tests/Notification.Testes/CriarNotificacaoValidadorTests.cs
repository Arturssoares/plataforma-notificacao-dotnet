using Notification.Aplicacao.Contratos;
using Notification.Aplicacao.Validacoes;
using Notification.Dominio.Enums;
using Xunit;

public class CriarNotificacaoValidadorTests
{
    [Fact]
    public void DeveFalharQuandoEmailInvalido()
    {
        var validator = new CriarNotificacaoValidador();
        var req = new CriarNotificacaoRequisicao(CanalNotificacao.Email, "invalido", "BoasVindas", new Dictionary<string, string>());

        var result = validator.Validate(req);

        Assert.False(result.IsValid);
    }
}
