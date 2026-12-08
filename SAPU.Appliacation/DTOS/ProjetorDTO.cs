using SAPU.Domain.Enum;

namespace SAPU.Appliacation.DTOS;

public class ProjetorDTO
{
    public int IdProjetor { get; set; }
    public int Numero { get; set; }
    public TipoProjetor Tipo { get; set; }
    public Estado Estado { get; set; }
    public bool Ativo { get; set; }
}
