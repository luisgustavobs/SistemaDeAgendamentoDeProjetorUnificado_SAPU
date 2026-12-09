namespace SAPU.Domain;

public class DiaAgendado
{
    public int IdDiaAgendado { get; set; }
    public int IdAgendamento { get; set; }
    public DayOfWeek Dia { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFim { get; set; }
    public Agendamento Agendamento { get; set; } = null!;
    public DateTime DataCadastro { get; set; }
    public bool Ativo { get; set; }

    private DiaAgendado()
    {
    }

    public DiaAgendado(DayOfWeek dia, TimeOnly horaInicio, TimeOnly horaFim)
    {
        if (horaFim <= horaInicio)
            throw new InvalidOperationException($"{dia.NomePtBr()}: o horário final deve ser depois do inicial.");

        Dia = dia;
        HoraInicio = horaInicio;
        HoraFim = horaFim;
        DataCadastro = DateTime.Now;
        Ativo = true;
    }

    public bool ConflitaCom(DiaAgendado outro)
    {
        return Dia == outro.Dia
            && HoraInicio < outro.HoraFim
            && outro.HoraInicio < HoraFim;
    }
}