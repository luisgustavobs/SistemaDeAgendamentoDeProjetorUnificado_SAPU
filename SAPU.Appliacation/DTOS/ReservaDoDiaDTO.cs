namespace SAPU.Appliacation.DTOS;

public class ReservaDoDiaDTO
{
    public int IdAgendamento { get; set; }
    public int IdProfessor { get; set; }
    public string NomeProfessor { get; set; } = string.Empty;
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFim { get; set; }
    public bool JaRetirado { get; set; }
}