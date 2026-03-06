namespace Notification.Dominio.Entidades;

public class RegistroProcessamento
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid NotificacaoId { get; set; }
    public string Acao { get; set; } = string.Empty;
    public string? Detalhes { get; set; }
    public DateTime CriadoEmUtc { get; set; } = DateTime.UtcNow;
}
