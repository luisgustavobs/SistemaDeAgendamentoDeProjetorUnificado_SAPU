namespace SAPU.Domain.Interfaces;

public interface IRegistroRepository
{
    Task<Registro?> ObterPorIdAsync(int idRegistro);
    Task<List<Registro>> ListarEmAbertoAsync();
    Task<List<Registro>> ListarDoDiaAsync(DateTime dia);
    Task AdicionarAsync(Registro registro);
    Task AtualizarAsync(Registro registro);
}