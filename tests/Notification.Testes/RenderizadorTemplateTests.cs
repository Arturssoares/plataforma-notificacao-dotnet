using Notification.Aplicacao.Servicos;
using Xunit;

public class RenderizadorTemplateTests
{
    [Fact]
    public void DeveRenderizarPlaceholders()
    {
        var svc = new RenderizadorTemplateServico();
        var texto = svc.Renderizar("Olá {{nome}}", new Dictionary<string, string> { ["nome"] = "Artur" });
        Assert.Equal("Olá Artur", texto);
    }
}
