using SAPU.Appliacation.DTOS;

namespace SAPU.Appliacation.Interfaces;

public interface IAgendamentoService
{
    Task<List<AgendamentoDTO>> ListarQuinzenaAtualAsync();
    Task<AgendamentoDTO> CriarAsync(NovoAgendamentoDTO dto);
    Task<int> CancelarAsync(int idAgendamento);
}