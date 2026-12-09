using Microsoft.EntityFrameworkCore;
using SAPU.Domain;
using SAPU.Domain.Enum;
using SAPU.Domain.Interfaces;

namespace SAPU.Infra.Data.Repositories;

public class AgendamentoRepository : IAgendamentoRepository
{
    private readonly SAPUDbContext _context;

    public AgendamentoRepository(SAPUDbContext context)
    {
        _context = context;
    }

    public async Task<Agendamento?> ObterPorIdAsync(int idAgendamento)
    {
        return await _context.Agendamentos
            .Include(a => a.Professor)
            .Include(a => a.DiaAgendados)
            .FirstOrDefaultAsync(a => a.IdAgendamento == idAgendamento);
    }

    public async Task<List<Agendamento>> ListarDaQuinzenaAsync(DateTime inicioQuinzena, StatusAgendamento? status = null)
    {
        var consulta = _context.Agendamentos
            .Include(a => a.Professor)
            .Include(a => a.DiaAgendados)
            .Where(a => a.DataInicio == inicioQuinzena);

        if (status != null)
            consulta = consulta.Where(a => a.Status == status);

        return await consulta
            .OrderBy(a => a.DataCadastro)
            .ToListAsync();
    }

    public async Task AdicionarAsync(Agendamento agendamento)
    {
        await _context.Agendamentos.AddAsync(agendamento);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Agendamento agendamento)
    {
        _context.Agendamentos.Update(agendamento);
        await _context.SaveChangesAsync();
    }
}