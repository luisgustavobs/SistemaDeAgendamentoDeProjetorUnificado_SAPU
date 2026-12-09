using Microsoft.EntityFrameworkCore;
using SAPU.Domain;
using SAPU.Domain.Enum;
using SAPU.Domain.Interfaces;

namespace SAPU.Infra.Data.Repositories;

public class PerifericoRepository : IPerifericoRepository
{
    private readonly SAPUDbContext _context;

    public PerifericoRepository(SAPUDbContext context)
    {
        _context = context;
    }

    public async Task<Periferico?> ObterPorIdAsync(int idPeriferico)
    {
        return await _context.Perifericos.FindAsync(idPeriferico);
    }

    public async Task<List<Periferico>> ListarAtivosAsync()
    {
        return await _context.Perifericos
            .Where(p => p.Ativo)
            .OrderBy(p => p.Tipo).ThenBy(p => p.Numero)
            .ToListAsync();
    }

    public async Task<List<Periferico>> ListarInativosAsync()
    {
        return await _context.Perifericos
            .Where(p => !p.Ativo)
            .OrderBy(p => p.Tipo).ThenBy(p => p.Numero)
            .ToListAsync();
    }

    public async Task<List<Periferico>> ListarPorTipoEEstadoAsync(TipoPerifericos tipo, Estado estado)
    {
        return await _context.Perifericos
            .Where(p => p.Ativo && p.Tipo == tipo && p.Estado == estado)
            .OrderBy(p => p.Numero)
            .ToListAsync();
    }

    public async Task<bool> NumeroExisteAsync(TipoPerifericos tipo, int numero)
    {
        return await _context.Perifericos.AnyAsync(p => p.Tipo == tipo && p.Numero == numero);
    }

    public async Task AdicionarAsync(Periferico periferico)
    {
        await _context.Perifericos.AddAsync(periferico);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Periferico periferico)
    {
        _context.Perifericos.Update(periferico);
        await _context.SaveChangesAsync();
    }
}