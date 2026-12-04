using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace SAPU.Appliacation.DTOS;

public class SincronizacaoResultadoDTO
{
    public int Cadastrados { get; set; }
    public int Atualizados { get; set; }
    public int Reativados { get; set; }
    public int Desativados { get; set; }
}