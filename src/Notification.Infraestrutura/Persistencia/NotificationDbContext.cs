using Microsoft.EntityFrameworkCore;
using Notification.Dominio.Entidades;

namespace Notification.Infraestrutura.Persistencia;

public class NotificationDbContext : DbContext
{
    public NotificationDbContext(DbContextOptions<NotificationDbContext> options) : base(options) { }

    public DbSet<TemplateMensagem> Templates => Set<TemplateMensagem>();
    public DbSet<Notificacao> Notificacoes => Set<Notificacao>();
    public DbSet<RegistroProcessamento> Registros => Set<RegistroProcessamento>();
    public DbSet<ControleRateLimit> ControlesRateLimit => Set<ControleRateLimit>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TemplateMensagem>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Nome).HasMaxLength(100).IsRequired();
            b.HasIndex(x => x.Nome).IsUnique();
            b.Property(x => x.Assunto).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<Notificacao>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Destinatario).HasMaxLength(200).IsRequired();
            b.Property(x => x.Assunto).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<RegistroProcessamento>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Acao).HasMaxLength(60).IsRequired();
        });

        modelBuilder.Entity<ControleRateLimit>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Chave).HasMaxLength(200).IsRequired();
            b.HasIndex(x => x.Chave).IsUnique();
        });
    }
}
