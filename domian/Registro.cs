namespace SAPU.Domain;

public class Registro
{
    public int IdRegistro { get; set; }
    public int? IdAgendamento { get; set; }
    public int IdProjetor { get; set; }
    public int IdProfessor { get; set; }
    public string Sala { get; set; } = string.Empty;
    public Professor Professor { get; set; } = null!;
    public Agendamento? Agendamento { get; set; }
    public Projetor Projetor { get; set; } = null!;
    public List<RegistroPeriferico> RegistroPerifericos { get; set; } = new();
    public DateTime HorarioRetirada { get; set; }
    public DateTime? HorarioDevolucao { get; set; }
    public DateTime DataCadastro { get; set; }
    public bool Ativo { get; set; }

    public bool EmAberto => HorarioDevolucao == null;

    private Registro()
    {
    }

    public Registro(int idProfessor, Projetor projetor, List<Periferico> perifericos, string sala, int? idAgendamento)
    {
        if (string.IsNullOrWhiteSpace(sala))
            throw new InvalidOperationException("Informe a sala.");

        projetor.Emprestar();
        foreach (var periferico in perifericos)
            periferico.Emprestar();

        IdProfessor = idProfessor;
        IdAgendamento = idAgendamento;
        IdProjetor = projetor.IdProjetor;
        Projetor = projetor;
        Sala = sala.Trim();
        RegistroPerifericos = perifericos.Select(p => new RegistroPeriferico
        {
            IdPeriferico = p.IdPeriferico,
            Periferico = p,
            DataCadastro = DateTime.Now,
            Ativo = true
        }).ToList();
        HorarioRetirada = DateTime.Now;
        DataCadastro = DateTime.Now;
        Ativo = true;
    }

    public void Devolver()
    {
        if (!EmAberto)
            throw new InvalidOperationException("Este registro já foi devolvido.");

        Projetor.ReceberDevolucao();
        foreach (var registroPeriferico in RegistroPerifericos)
            registroPeriferico.Periferico.ReceberDevolucao();

        HorarioDevolucao = DateTime.Now;
    }
}