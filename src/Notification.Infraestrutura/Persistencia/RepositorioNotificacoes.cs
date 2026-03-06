using Microsoft.EntityFrameworkCore;
using Notification.Aplicacao.Abstracoes;
using Notification.Dominio.Entidades;

namespace Notification.Infraestrutura.Persistencia;

public class RepositorioNotificacoes : IRepositorioNotificacoes
{
    private readonly NotificationDbContext _db;
    public RepositorioNotificacoes(NotificationDbContext db) => _db = db;

    public async Task AdicionarTemplateAsync(TemplateMensagem template, CancellationToken ct) =>
        await _db.Templates.AddAsync(template, ct);

    public Task<TemplateMensagem?> ObterTemplatePorNomeAsync(string nome, CancellationToken ct) =>
        _db.Templates.AsNoTracking().FirstOrDefaultAsync(x => x.Nome == nome, ct);

    public Task<List<TemplateMensagem>> ListarTemplatesAsync(CancellationToken ct) =>
        _db.Templates.AsNoTracking().OrderBy(x => x.Nome).ToListAsync(ct);

    public async Task AdicionarNotificacaoAsync(Notificacao notificacao, CancellationToken ct) =>
        await _db.Notificacoes.AddAsync(notificacao, ct);

    public Task<Notificacao?> ObterNotificacaoAsync(Guid id, CancellationToken ct) =>
        _db.Notificacoes.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<Notificacao>> ListarDlqAsync(CancellationToken ct) =>
        _db.Notificacoes.AsNoTracking()
            .Where(x => x.Status == Dominio.Enums.StatusNotificacao.MortaNaFila)
            .OrderByDescending(x => x.CriadoEmUtc)
            .ToListAsync(ct);

    public async Task AdicionarRegistroAsync(RegistroProcessamento registro, CancellationToken ct) =>
        await _db.Registros.AddAsync(registro, ct);

    public Task<List<RegistroProcessamento>> ListarRegistrosAsync(CancellationToken ct) =>
        _db.Registros.AsNoTracking().OrderByDescending(x => x.CriadoEmUtc).Take(200).ToListAsync(ct);

    public async Task<bool> PodeEnviarDentroDaJanelaAsync(string chave, int maximo, TimeSpan janela, CancellationToken ct)
    {
        var agora = DateTime.UtcNow;
        var atual = await _db.ControlesRateLimit.FirstOrDefaultAsync(x => x.Chave == chave, ct);

        if (atual is null)
        {
            await _db.ControlesRateLimit.AddAsync(new ControleRateLimit
            {
                Chave = chave,
                Quantidade = 1,
                JanelaIniciadaEmUtc = agora
            }, ct);

            await _db.SaveChangesAsync(ct);
            return true;
        }

        if (atual.JanelaIniciadaEmUtc.Add(janela) < agora)
        {
            atual.JanelaIniciadaEmUtc = agora;
            atual.Quantidade = 1;
            await _db.SaveChangesAsync(ct);
            return true;
        }

        if (atual.Quantidade >= maximo)
            return false;

        atual.Quantidade++;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public Task SalvarAsync(CancellationToken ct) => _db.SaveChangesAsync(ct);
}
