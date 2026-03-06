namespace Notification.Dominio.Entidades;

public class ControleRateLimit
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Chave { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public DateTime JanelaIniciadaEmUtc { get; set; }
}
