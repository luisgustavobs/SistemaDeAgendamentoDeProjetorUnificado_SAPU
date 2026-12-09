using SAPU.Appliacation.DTOS;

namespace SAPU.Appliacation.Interfaces;

public interface IPerifericoService
{
    Task<PerifericoDTO?> ObterPorIdAsync(int idPeriferico);
    Task<List<PerifericoDTO>> ListarAtivosAsync();
    Task<List<PerifericoDTO>> ListarInativosAsync();
    Task<PerifericoDTO> CadastrarAsync(PerifericoDTO dto);
    Task AtualizarAsync(PerifericoDTO dto);
    Task DesativarAsync(int idPeriferico);
    Task ReativarAsync(int idPeriferico);
    Task EnviarParaManutencaoAsync(int idPeriferico);
    Task LiberarDaManutencaoAsync(int idPeriferico);
}