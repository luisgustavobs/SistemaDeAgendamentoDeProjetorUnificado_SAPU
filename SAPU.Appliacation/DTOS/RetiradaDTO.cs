namespace SAPU.Appliacation.DTOS;

public class RetiradaDTO
{
    public int? IdAgendamento { get; set; }
    public int IdProfessor { get; set; }
    public int IdProjetor { get; set; }
    public string Sala { get; set; } = string.Empty;
    public List<int> IdsPerifericos { get; set; } = new();
    public bool ConfirmarMesmoAssim { get; set; }
}