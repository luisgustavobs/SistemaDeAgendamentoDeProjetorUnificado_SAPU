using Microsoft.EntityFrameworkCore;
using SAPU.Domain;
using SAPU.Domain.Interfaces;

namespace SAPU.Infra.Data.Repositories;

public class ProfessorRepository : IProfessorRepository
{
    private readonly SAPUDbContext _context;

    public ProfessorRepository(SAPUDbContext context)
    {
        _context = context;
    }

    public async Task<Professor?> ObterPorIdAsync(int idProfessor)
    {
        return await _context.Professores.FindAsync(idProfessor);
    }

    public async Task<Professor?> ObterPorMatriculaAsync(string matricula)
    {
        return await _context.Professores
            .FirstOrDefaultAsync(p => p.Matricula == matricula);
    }

    public async Task<List<Professor>> ListarAtivosAsync()
    {
        return await _context.Professores
            .Where(p => p.Ativo)
            .ToListAsync();
    }

    public async Task<bool> MatriculaExisteAsync(string matricula)
    {
        return await _context.Professores
            .AnyAsync(p => p.Matricula == matricula);
    }

    public async Task AdicionarAsync(Professor professor)
    {
        await _context.Professores.AddAsync(professor);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Professor professor)
    {
        _context.Professores.Update(professor);
        await _context.SaveChangesAsync();
    }
    public async Task<List<Professor>> ListarInativosAsync()
    {
        return await _context.Professores
            .Where(p => !p.Ativo)
            .ToListAsync();
    }
}