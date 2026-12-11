using SAPU.Appliacation.DTOS;

namespace SAPU.Appliacation.Interfaces;

public interface IRegistroService
{
    Task<List<ReservaDoDiaDTO>> ListarReservasDeHojeAsync();
    Task<List<RegistroDTO>> ListarEmAbertoAsync();
    Task RegistrarRetiradaAsync(RetiradaDTO dto);
    Task RegistrarDevolucaoAsync(int idRegistro);
}