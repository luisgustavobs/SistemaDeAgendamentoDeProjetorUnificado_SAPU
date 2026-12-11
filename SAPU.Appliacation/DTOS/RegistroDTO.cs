namespace SAPU.Appliacation.DTOS;

public class RegistroDTO
{
    public int IdRegistro { get; set; }
    public string NomeProfessor { get; set; } = string.Empty;
    public int NumeroProjetor { get; set; }
    public string Sala { get; set; } = string.Empty;
    public DateTime HorarioRetirada { get; set; }
    public DateTime? HorarioDevolucao { get; set; }
    public bool Avulso { get; set; }
    public List<string> Perifericos { get; set; } = new();
}
