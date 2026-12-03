using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAPU.Appliacation.DTOS;

public class ProfessorDTO
{
    public int IdProfessor { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Matricula { get; set; } = string.Empty;
    public bool Ativo { get; set; }
}
