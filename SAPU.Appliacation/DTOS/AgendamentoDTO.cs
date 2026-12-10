using SAPU.Domain.Enum;

namespace SAPU.Appliacation.DTOS;

public class AgendamentoDTO
{
    public int IdAgendamento { get; set; }
    public int IdProfessor { get; set; }
    public string NomeProfessor { get; set; } = string.Empty;
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public StatusAgendamento Status { get; set; }
    public int? PosicaoEspera { get; set; }
    public List<DiaAgendadoDTO> Dias { get; set; } = new();
}