using SAPU.Appliacation.DTOS;
using SAPU.Appliacation.Extensions;
using SAPU.Appliacation.Interfaces;
using SAPU.Domain;
using SAPU.Domain.Interfaces;

namespace SAPU.Appliacation.Services;

public class PerifericoService : IPerifericoService
{
    private readonly IPerifericoRepository _perifericoRepository;

    public PerifericoService(IPerifericoRepository perifericoRepository)
    {
        _perifericoRepository = perifericoRepository;
    }

    public async Task<PerifericoDTO?> ObterPorIdAsync(int idPeriferico)
    {
        var periferico = await _perifericoRepository.ObterPorIdAsync(idPeriferico);
        return periferico == null ? null : ParaDTO(periferico);
    }

    public async Task<List<PerifericoDTO>> ListarAtivosAsync()
    {
        var perifericos = await _perifericoRepository.ListarAtivosAsync();
        return perifericos.Select(ParaDTO).ToList();
    }

    public async Task<List<PerifericoDTO>> ListarInativosAsync()
    {
        var perifericos = await _perifericoRepository.ListarInativosAsync();
        return perifericos.Select(ParaDTO).ToList();
    }

    public async Task<PerifericoDTO> CadastrarAsync(PerifericoDTO dto)
    {
        Validar(dto);

        if (await _perifericoRepository.NumeroExisteAsync(dto.Tipo, dto.Numero))
            throw new InvalidOperationException($"Já existe um {dto.Tipo.NomeExibicao()} com o número {dto.Numero}.");

        var periferico = new Periferico(dto.Tipo, dto.Numero);
        await _perifericoRepository.AdicionarAsync(periferico);

        return ParaDTO(periferico);
    }

    public async Task AtualizarAsync(PerifericoDTO dto)
    {
        Validar(dto);

        var periferico = await ObterOuFalharAsync(dto.IdPeriferico);

        var identificacaoMudou = periferico.Tipo != dto.Tipo || periferico.Numero != dto.Numero;
        if (identificacaoMudou && await _perifericoRepository.NumeroExisteAsync(dto.Tipo, dto.Numero))
            throw new InvalidOperationException($"Já existe um {dto.Tipo.NomeExibicao()} com o número {dto.Numero}.");

        periferico.Tipo = dto.Tipo;
        periferico.Numero = dto.Numero;

        await _perifericoRepository.AtualizarAsync(periferico);
    }

    public async Task DesativarAsync(int idPeriferico)
    {
        var periferico = await ObterOuFalharAsync(idPeriferico);
        periferico.Desativar();
        await _perifericoRepository.AtualizarAsync(periferico);
    }

    public async Task ReativarAsync(int idPeriferico)
    {
        var periferico = await ObterOuFalharAsync(idPeriferico);
        periferico.Reativar();
        await _perifericoRepository.AtualizarAsync(periferico);
    }

    public async Task EnviarParaManutencaoAsync(int idPeriferico)
    {
        var periferico = await ObterOuFalharAsync(idPeriferico);
        periferico.EnviarParaManutencao();
        await _perifericoRepository.AtualizarAsync(periferico);
    }

    public async Task LiberarDaManutencaoAsync(int idPeriferico)
    {
        var periferico = await ObterOuFalharAsync(idPeriferico);
        periferico.LiberarDaManutencao();
        await _perifericoRepository.AtualizarAsync(periferico);
    }

    private async Task<Periferico> ObterOuFalharAsync(int idPeriferico)
    {
        return await _perifericoRepository.ObterPorIdAsync(idPeriferico)
            ?? throw new InvalidOperationException("Periférico não encontrado.");
    }

    private static void Validar(PerifericoDTO dto)
    {
        if (dto.Numero <= 0)
            throw new InvalidOperationException("O número do periférico deve ser maior que zero.");

        if (!System.Enum.IsDefined(dto.Tipo))
            throw new InvalidOperationException("Selecione um tipo de periférico válido.");
    }

    private static PerifericoDTO ParaDTO(Periferico periferico)
    {
        return new PerifericoDTO
        {
            IdPeriferico = periferico.IdPeriferico,
            Tipo = periferico.Tipo,
            Numero = periferico.Numero,
            Estado = periferico.Estado,
            Ativo = periferico.Ativo
        };
    }
}