using SAPU.Appliacation.DTOS;

namespace SAPU.Appliacation.Interfaces;

public interface IProfessorService
{
    Task<ProfessorDTO?> ObterPorIdAsync(int idProfessor);
    Task<List<ProfessorDTO>> ListarAtivosAsync();
    Task<ProfessorDTO> CadastrarAsync(ProfessorDTO dto);
    Task AtualizarAsync(ProfessorDTO dto);
    Task DesativarAsync(int idProfessor);
    Task<List<ProfessorDTO>> ListarInativosAsync();
    Task ReativarAsync(int idProfessor);
    Task<SincronizacaoResultadoDTO> SincronizarAsync();
}
