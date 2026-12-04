using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SAPU.Appliacation.DTOS;

namespace SAPU.Appliacation.Interfaces;

public interface IInstituicaoClient
{
    Task<List<ProfessorInstituicaoDTO>> ListarProfessoresAsync();
}
