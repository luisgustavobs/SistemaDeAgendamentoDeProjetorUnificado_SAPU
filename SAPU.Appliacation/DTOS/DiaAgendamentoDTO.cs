namespace SAPU.Appliacation.DTOS;

public class DiaAgendadoDTO
{
    public bool Selecionado { get; set; }
    public DayOfWeek Dia { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFim { get; set; }
}
