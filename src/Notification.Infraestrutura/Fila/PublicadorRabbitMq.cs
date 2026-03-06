using System.Text;
using RabbitMQ.Client;
using Notification.Aplicacao.Abstracoes;

namespace Notification.Infraestrutura.Fila;

public class PublicadorRabbitMq : IPublicadorFilas, IDisposable
{
    public const string FilaPrincipal = "notification.processar";
    public const string FilaDlq = "notification.dlq";

    private readonly IConnection _conn;
    private readonly IModel _ch;

    public PublicadorRabbitMq(string host, string user, string pass)
    {
        var factory = new ConnectionFactory
        {
            HostName = host,
            UserName = user,
            Password = pass
        };

        _conn = factory.CreateConnection();
        _ch = _conn.CreateModel();
        _ch.QueueDeclare(FilaPrincipal, durable: true, exclusive: false, autoDelete: false);
        _ch.QueueDeclare(FilaDlq, durable: true, exclusive: false, autoDelete: false);
    }

    public Task PublicarNotificacaoAsync(Guid notificacaoId, CancellationToken ct)
    {
        var body = Encoding.UTF8.GetBytes(notificacaoId.ToString());
        _ch.BasicPublish("", FilaPrincipal, null, body);
        return Task.CompletedTask;
    }

    public void PublicarDlq(Guid notificacaoId)
    {
        var body = Encoding.UTF8.GetBytes(notificacaoId.ToString());
        _ch.BasicPublish("", FilaDlq, null, body);
    }

    public void Dispose()
    {
        try { _ch.Close(); } catch { }
        try { _conn.Close(); } catch { }
    }
}
