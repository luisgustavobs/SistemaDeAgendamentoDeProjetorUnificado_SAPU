using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Json;
using SAPU.Appliacation.DTOS;
using SAPU.Appliacation.Interfaces;

namespace SAPU.Infra.Integracoes;

public class InstituicaoClient : IInstituicaoClient
{
    private readonly HttpClient _httpClient;

    public InstituicaoClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ProfessorInstituicaoDTO>> ListarProfessoresAsync()
    {
        var professores = await _httpClient
            .GetFromJsonAsync<List<ProfessorInstituicaoDTO>>("api/professores");

        return professores ?? new List<ProfessorInstituicaoDTO>();
    }
}
