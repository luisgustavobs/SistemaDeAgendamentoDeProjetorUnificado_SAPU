namespace SAPU.Appliacation.DTOS;

public class NovoAgendamentoDTO
{
    public int IdProfessor { get; set; }
    public List<DiaAgendadoDTO> Dias { get; set; } = new();

    public static NovoAgendamentoDTO ComDiasDaSemana()
    {
        var dias = new[]
        {
            DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
            DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday
        };

        return new NovoAgendamentoDTO
        {
            Dias = dias.Select(d => new DiaAgendadoDTO
            {
                Dia = d,
                HoraInicio = new TimeOnly(8, 0),
                HoraFim = new TimeOnly(10, 0)
            }).ToList()
        };
    }
}