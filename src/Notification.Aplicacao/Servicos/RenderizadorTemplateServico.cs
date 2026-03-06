namespace Notification.Aplicacao.Servicos;

public class RenderizadorTemplateServico
{
    public string Renderizar(string template, Dictionary<string, string> dados)
    {
        var resultado = template;
        foreach (var item in dados)
        {
            resultado = resultado.Replace("{{" + item.Key + "}}", item.Value, StringComparison.OrdinalIgnoreCase);
        }
        return resultado;
    }
}
