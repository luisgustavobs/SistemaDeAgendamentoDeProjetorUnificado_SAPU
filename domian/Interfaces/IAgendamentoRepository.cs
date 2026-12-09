using SAPU.Domain.Enum;

namespace SAPU.Domain.Interfaces;

public interface IAgendamentoRepository
{
    Task<Agendamento?> ObterPorIdAsync(int idAgendamento);
    Task<List<Agendamento>> ListarDaQuinzenaAsync(DateTime inicioQuinzena, StatusAgendamento? status = null);
    Task AdicionarAsync(Agendamento agendamento);
    Task AtualizarAsync(Agendamento agendamento);
}