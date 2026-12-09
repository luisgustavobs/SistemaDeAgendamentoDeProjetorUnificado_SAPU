using Microsoft.EntityFrameworkCore;
using SAPU.Domain;
using SAPU.Domain.Enum;
using SAPU.Domain.Interfaces;

namespace SAPU.Infra.Data.Repositories;

public class ProjetorRepository : IProjetorRepository
{
    private readonly SAPUDbContext _context;

    public ProjetorRepository(SAPUDbContext context)
    {
        _context = context;
    }

    public async Task<Projetor?> ObterPorIdAsync(int idProjetor)
    {
        return await _context.Projetores.FindAsync(idProjetor);
    }
    public async Task<int> ContarDisponiveisParaAgendamentoAsync()
    {
        return await _context.Projetores
            .CountAsync(p => p.Ativo && p.Estado != Estado.EmManutencao);
    }

    public async Task<Projetor?> ObterPorNumeroAsync(int numero)
    {
        return await _context.Projetores.FirstOrDefaultAsync(p => p.Numero == numero);
    }

    public async Task<List<Projetor>> ListarAtivosAsync()
    {
        return await _context.Projetores
            .Where(p => p.Ativo)
            .OrderBy(p => p.Numero)
            .ToListAsync();
    }

    public async Task<List<Projetor>> ListarInativosAsync()
    {
        return await _context.Projetores
            .Where(p => !p.Ativo)
            .OrderBy(p => p.Numero)
            .ToListAsync();
    }

    public async Task<List<Projetor>> ListarPorEstadoAsync(Estado estado)
    {
        return await _context.Projetores
            .Where(p => p.Ativo && p.Estado == estado)
            .OrderBy(p => p.Numero)
            .ToListAsync();
    }

    public async Task<bool> NumeroExisteAsync(int numero)
    {
        return await _context.Projetores.AnyAsync(p => p.Numero == numero);
    }

    public async Task AdicionarAsync(Projetor projetor)
    {
        await _context.Projetores.AddAsync(projetor);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Projetor projetor)
    {
        _context.Projetores.Update(projetor);
        await _context.SaveChangesAsync();
    }
}
