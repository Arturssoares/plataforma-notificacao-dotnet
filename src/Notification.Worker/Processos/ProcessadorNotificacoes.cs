using System.Text;
using Microsoft.EntityFrameworkCore;
using Notification.Dominio.Entidades;
using Notification.Infraestrutura.Fila;
using Notification.Infraestrutura.Persistencia;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Notification.Worker.Processos;

public class ProcessadorNotificacoes : BackgroundService
{
    private readonly IServiceProvider _sp;
    private readonly IConfiguration _cfg;
    private readonly ILogger<ProcessadorNotificacoes> _logger;

    private IConnection? _conn;
    private IModel? _ch;

    public ProcessadorNotificacoes(IServiceProvider sp, IConfiguration cfg, ILogger<ProcessadorNotificacoes> logger)
    {
        _sp = sp;
        _cfg = cfg;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var host = _cfg["RabbitMq:Host"] ?? "rabbitmq";
        var user = _cfg["RabbitMq:Username"] ?? "guest";
        var pass = _cfg["RabbitMq:Password"] ?? "guest";

        var factory = new ConnectionFactory
        {
            HostName = host,
            UserName = user,
            Password = pass,
            DispatchConsumersAsync = true
        };

        _conn = factory.CreateConnection();
        _ch = _conn.CreateModel();
        _ch.QueueDeclare(PublicadorRabbitMq.FilaPrincipal, durable: true, exclusive: false, autoDelete: false);
        _ch.QueueDeclare(PublicadorRabbitMq.FilaDlq, durable: true, exclusive: false, autoDelete: false);

        var consumer = new AsyncEventingBasicConsumer(_ch);
        consumer.Received += async (_, ea) =>
        {
            var idTexto = Encoding.UTF8.GetString(ea.Body.ToArray());
            if (!Guid.TryParse(idTexto, out var notificacaoId))
            {
                _ch.BasicAck(ea.DeliveryTag, false);
                return;
            }

            using var scope = _sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();

            var n = await db.Notificacoes.FirstOrDefaultAsync(x => x.Id == notificacaoId, stoppingToken);
            if (n is null)
            {
                _ch.BasicAck(ea.DeliveryTag, false);
                return;
            }

            try
            {
                n.MarcarComoProcessando();
                await db.Registros.AddAsync(new RegistroProcessamento
                {
                    NotificacaoId = n.Id,
                    Acao = "PROCESSANDO",
                    Detalhes = $"Tentativa atual: {n.Tentativas + 1}"
                }, stoppingToken);

                var falhaSimulada = n.Destinatario.Contains("falha", StringComparison.OrdinalIgnoreCase);
                if (falhaSimulada && n.Tentativas < 2)
                    throw new InvalidOperationException("Falha simulada de entrega.");

                n.MarcarComoEnviada();
                await db.Registros.AddAsync(new RegistroProcessamento
                {
                    NotificacaoId = n.Id,
                    Acao = "ENVIADA",
                    Detalhes = $"Canal: {n.Canal}"
                }, stoppingToken);

                await db.SaveChangesAsync(stoppingToken);
                _ch.BasicAck(ea.DeliveryTag, false);
            }
            catch (Exception ex)
            {
                if (n.Tentativas >= 4)
                {
                    n.MoverParaDlq(ex.Message);
                    await db.Registros.AddAsync(new RegistroProcessamento
                    {
                        NotificacaoId = n.Id,
                        Acao = "DLQ",
                        Detalhes = ex.Message
                    }, stoppingToken);

                    using var pubDlq = new PublicadorRabbitMq(host, user, pass);
                    pubDlq.PublicarDlq(n.Id);
                    _ch.BasicAck(ea.DeliveryTag, false);
                }
                else
                {
                    var segundos = Math.Pow(2, n.Tentativas + 1);
                    var proxima = DateTime.UtcNow.AddSeconds(segundos);
                    n.MarcarFalha(ex.Message, proxima);

                    await db.Registros.AddAsync(new RegistroProcessamento
                    {
                        NotificacaoId = n.Id,
                        Acao = "RETRY",
                        Detalhes = $"Próxima tentativa em {proxima:O}. Erro: {ex.Message}"
                    }, stoppingToken);

                    await db.SaveChangesAsync(stoppingToken);

                    _ = Task.Run(async () =>
                    {
                        await Task.Delay(TimeSpan.FromSeconds(segundos), stoppingToken);
                        using var pub = new PublicadorRabbitMq(host, user, pass);
                        await pub.PublicarNotificacaoAsync(n.Id, stoppingToken);
                    }, stoppingToken);

                    _ch.BasicAck(ea.DeliveryTag, false);
                }

                await db.SaveChangesAsync(stoppingToken);
                _logger.LogError(ex, "Erro ao processar notificação {NotificacaoId}", n.Id);
            }
        };

        _ch.BasicConsume(PublicadorRabbitMq.FilaPrincipal, autoAck: false, consumer: consumer);
        return Task.CompletedTask;
    }

    public override void Dispose()
    {
        try { _ch?.Close(); } catch { }
        try { _conn?.Close(); } catch { }
        base.Dispose();
    }
}
