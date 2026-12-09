using SAPU.Appliacation.DTOS;

namespace SAPU.Appliacation.Interfaces;

public interface IProjetorService
{
    Task<ProjetorDTO?> ObterPorIdAsync(int idProjetor);
    Task<List<ProjetorDTO>> ListarAtivosAsync();
    Task<List<ProjetorDTO>> ListarInativosAsync();
    Task<ProjetorDTO> CadastrarAsync(ProjetorDTO dto);
    Task AtualizarAsync(ProjetorDTO dto);
    Task DesativarAsync(int idProjetor);
    Task ReativarAsync(int idProjetor);
    Task EnviarParaManutencaoAsync(int idProjetor);
    Task LiberarDaManutencaoAsync(int idProjetor);
}
