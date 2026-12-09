using SAPU.Appliacation.DTOS;
using SAPU.Appliacation.Interfaces;
using SAPU.Domain;
using SAPU.Domain.Interfaces;

namespace SAPU.Appliacation.Services;

public class ProjetorService : IProjetorService
{
    private readonly IProjetorRepository _projetorRepository;

    public ProjetorService(IProjetorRepository projetorRepository)
    {
        _projetorRepository = projetorRepository;
    }

    public async Task<ProjetorDTO?> ObterPorIdAsync(int idProjetor)
    {
        var projetor = await _projetorRepository.ObterPorIdAsync(idProjetor);
        return projetor == null ? null : ParaDTO(projetor);
    }

    public async Task<List<ProjetorDTO>> ListarAtivosAsync()
    {
        var projetores = await _projetorRepository.ListarAtivosAsync();
        return projetores.Select(ParaDTO).ToList();
    }

    public async Task<List<ProjetorDTO>> ListarInativosAsync()
    {
        var projetores = await _projetorRepository.ListarInativosAsync();
        return projetores.Select(ParaDTO).ToList();
    }

    public async Task<ProjetorDTO> CadastrarAsync(ProjetorDTO dto)
    {
        Validar(dto);

        if (await _projetorRepository.NumeroExisteAsync(dto.Numero))
            throw new InvalidOperationException($"Já existe um projetor com o número {dto.Numero}.");

        var projetor = new Projetor(dto.Numero, dto.Tipo);
        await _projetorRepository.AdicionarAsync(projetor);

        return ParaDTO(projetor);
    }

    public async Task AtualizarAsync(ProjetorDTO dto)
    {
        Validar(dto);

        var projetor = await ObterOuFalharAsync(dto.IdProjetor);

        var numeroMudou = projetor.Numero != dto.Numero;
        if (numeroMudou && await _projetorRepository.NumeroExisteAsync(dto.Numero))
            throw new InvalidOperationException($"Já existe um projetor com o número {dto.Numero}.");

        projetor.Numero = dto.Numero;
        projetor.Tipo = dto.Tipo;

        await _projetorRepository.AtualizarAsync(projetor);
    }

    public async Task DesativarAsync(int idProjetor)
    {
        var projetor = await ObterOuFalharAsync(idProjetor);
        projetor.Desativar();
        await _projetorRepository.AtualizarAsync(projetor);
    }

    public async Task ReativarAsync(int idProjetor)
    {
        var projetor = await ObterOuFalharAsync(idProjetor);
        projetor.Reativar();
        await _projetorRepository.AtualizarAsync(projetor);
    }

    public async Task EnviarParaManutencaoAsync(int idProjetor)
    {
        var projetor = await ObterOuFalharAsync(idProjetor);
        projetor.EnviarParaManutencao();
        await _projetorRepository.AtualizarAsync(projetor);
    }

    public async Task LiberarDaManutencaoAsync(int idProjetor)
    {
        var projetor = await ObterOuFalharAsync(idProjetor);
        projetor.LiberarDaManutencao();
        await _projetorRepository.AtualizarAsync(projetor);
    }

    private async Task<Projetor> ObterOuFalharAsync(int idProjetor)
    {
        return await _projetorRepository.ObterPorIdAsync(idProjetor)
            ?? throw new InvalidOperationException("Projetor não encontrado.");
    }

    private static void Validar(ProjetorDTO dto)
    {
        if (dto.Numero <= 0)
            throw new InvalidOperationException("O número do projetor deve ser maior que zero.");

        if (!System.Enum.IsDefined(dto.Tipo))
            throw new InvalidOperationException("Selecione um tipo de projetor válido.");
    }

    private static ProjetorDTO ParaDTO(Projetor projetor)
    {
        return new ProjetorDTO
        {
            IdProjetor = projetor.IdProjetor,
            Numero = projetor.Numero,
            Tipo = projetor.Tipo,
            Estado = projetor.Estado,
            Ativo = projetor.Ativo
        };
    }
}

