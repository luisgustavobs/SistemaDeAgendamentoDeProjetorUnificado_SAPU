using SAPU.Domain.Enum;

namespace SAPU.Appliacation.DTOS;

public class PerifericoDTO
{
    public int IdPeriferico { get; set; }
    public TipoPerifericos Tipo { get; set; }
    public int Numero { get; set; }
    public Estado Estado { get; set; }
    public bool Ativo { get; set; }
}
