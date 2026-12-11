using Microsoft.EntityFrameworkCore;
using SAPU.Domain;
using SAPU.Domain.Interfaces;

namespace SAPU.Infra.Data.Repositories;

public class RegistroRepository : IRegistroRepository
{
    private readonly SAPUDbContext _context;

    public RegistroRepository(SAPUDbContext context)
    {
        _context = context;
    }

    public async Task<Registro?> ObterPorIdAsync(int idRegistro)
    {
        return await ComDetalhes().FirstOrDefaultAsync(r => r.IdRegistro == idRegistro);
    }

    public async Task<List<Registro>> ListarEmAbertoAsync()
    {
        return await ComDetalhes()
            .Where(r => r.HorarioDevolucao == null)
            .OrderBy(r => r.HorarioRetirada)
            .ToListAsync();
    }

    public async Task<List<Registro>> ListarDoDiaAsync(DateTime dia)
    {
        var inicio = dia.Date;
        var fim = inicio.AddDays(1);

        return await ComDetalhes()
            .Where(r => r.HorarioRetirada >= inicio && r.HorarioRetirada < fim)
            .ToListAsync();
    }

    public async Task AdicionarAsync(Registro registro)
    {
        await _context.Registros.AddAsync(registro);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Registro registro)
    {
        _context.Registros.Update(registro);
        await _context.SaveChangesAsync();
    }

    private IQueryable<Registro> ComDetalhes()
    {
        return _context.Registros
            .Include(r => r.Professor)
            .Include(r => r.Projetor)
            .Include(r => r.RegistroPerifericos).ThenInclude(rp => rp.Periferico);
    }
}