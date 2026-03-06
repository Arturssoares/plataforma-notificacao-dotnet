using Notification.Dominio.Enums;

namespace Notification.Dominio.Entidades;

public class Notificacao
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public CanalNotificacao Canal { get; set; }
    public string Destinatario { get; set; } = string.Empty;
    public string Assunto { get; set; } = string.Empty;
    public string ConteudoFinal { get; set; } = string.Empty;
    public StatusNotificacao Status { get; set; } = StatusNotificacao.Pendente;
    public int Tentativas { get; set; }
    public DateTime CriadoEmUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ProximaTentativaEmUtc { get; set; }
    public string? UltimoErro { get; set; }

    public void MarcarComoProcessando() => Status = StatusNotificacao.Processando;

    public void MarcarComoEnviada()
    {
        Status = StatusNotificacao.Enviada;
        UltimoErro = null;
        ProximaTentativaEmUtc = null;
    }

    public void MarcarFalha(string erro, DateTime proximaTentativa)
    {
        Tentativas++;
        Status = StatusNotificacao.Falhou;
        UltimoErro = erro;
        ProximaTentativaEmUtc = proximaTentativa;
    }

    public void MoverParaDlq(string erro)
    {
        Status = StatusNotificacao.MortaNaFila;
        UltimoErro = erro;
        ProximaTentativaEmUtc = null;
    }
}
