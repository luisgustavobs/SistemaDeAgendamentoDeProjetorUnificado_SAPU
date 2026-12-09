using SAPU.Domain.Enum;

namespace SAPU.Domain;

public class Agendamento
{
    public int IdAgendamento { get; set; }
    public int IdProfessor { get; set; }
    public Professor Professor { get; set; } = null!;
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public StatusAgendamento Status { get; set; }
    public List<DiaAgendado> DiaAgendados { get; set; } = new();
    public List<Registro> Registros { get; set; } = new();
    public DateTime DataCadastro { get; set; }

    private Agendamento()
    {
    }

    public Agendamento(int idProfessor, Quinzena quinzena, List<DiaAgendado> dias)
    {
        if (dias.Count == 0)
            throw new InvalidOperationException("Selecione pelo menos um dia da semana.");

        if (dias.GroupBy(d => d.Dia).Any(g => g.Count() > 1))
            throw new InvalidOperationException("Cada dia da semana só pode aparecer uma vez.");

        IdProfessor = idProfessor;
        DataInicio = quinzena.Inicio;
        DataFim = quinzena.Fim;
        DiaAgendados = dias;
        Status = StatusAgendamento.Confirmado;
        DataCadastro = DateTime.Now;
    }

    public bool ConflitaCom(DiaAgendado dia)
    {
        return DiaAgendados.Any(d => d.ConflitaCom(dia));
    }

    public void ColocarEmEspera()
    {
        Status = StatusAgendamento.EmEspera;
    }

    public void Confirmar()
    {
        if (Status != StatusAgendamento.EmEspera)
            throw new InvalidOperationException("Só é possível confirmar um agendamento da lista de espera.");

        Status = StatusAgendamento.Confirmado;
    }

    public void Cancelar()
    {
        if (Status == StatusAgendamento.Cancelado)
            throw new InvalidOperationException("Este agendamento já foi cancelado.");

        Status = StatusAgendamento.Cancelado;
    }
}