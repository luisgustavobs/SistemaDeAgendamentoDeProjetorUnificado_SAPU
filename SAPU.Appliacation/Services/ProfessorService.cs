using SAPU.Appliacation.DTOS;
using SAPU.Appliacation.Interfaces;
using SAPU.Domain;
using SAPU.Domain.Interfaces;

namespace SAPU.Appliacation.Services;

public class ProfessorService : IProfessorService
{
    private readonly IProfessorRepository _professorRepository;
    private readonly IInstituicaoClient _instituicaoClient;

    public ProfessorService(IProfessorRepository professorRepository, IInstituicaoClient instituicaoClient)
    {
        _professorRepository = professorRepository;
        _instituicaoClient = instituicaoClient;
    }

    public async Task<ProfessorDTO?> ObterPorIdAsync(int idProfessor)
    {
        var professor = await _professorRepository.ObterPorIdAsync(idProfessor);
        return professor == null ? null : ParaDTO(professor);
    }

    public async Task<List<ProfessorDTO>> ListarAtivosAsync()
    {
        var professores = await _professorRepository.ListarAtivosAsync();
        return professores.Select(ParaDTO).ToList();
    }

    public async Task<ProfessorDTO> CadastrarAsync(ProfessorDTO dto)
    {
        Validar(dto);

        if (await _professorRepository.MatriculaExisteAsync(dto.Matricula))
            throw new InvalidOperationException("Já existe um professor com esta matrícula.");

        var professor = new Professor(dto.Nome, dto.Matricula);
        await _professorRepository.AdicionarAsync(professor);

        return ParaDTO(professor);
    }

    public async Task AtualizarAsync(ProfessorDTO dto)
    {
        Validar(dto);

        var professor = await _professorRepository.ObterPorIdAsync(dto.IdProfessor)
            ?? throw new InvalidOperationException("Professor não encontrado.");

        var matriculaMudou = professor.Matricula != dto.Matricula;
        if (matriculaMudou && await _professorRepository.MatriculaExisteAsync(dto.Matricula))
            throw new InvalidOperationException("Já existe um professor com esta matrícula.");

        professor.Nome = dto.Nome;
        professor.Matricula = dto.Matricula;

        await _professorRepository.AtualizarAsync(professor);
    }

    public async Task DesativarAsync(int idProfessor)
    {
        var professor = await _professorRepository.ObterPorIdAsync(idProfessor)
            ?? throw new InvalidOperationException("Professor não encontrado.");

        professor.Ativo = false;
        await _professorRepository.AtualizarAsync(professor);
    }

    private static void Validar(ProfessorDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome))
            throw new InvalidOperationException("O nome é obrigatório.");

        if (string.IsNullOrWhiteSpace(dto.Matricula))
            throw new InvalidOperationException("A matrícula é obrigatória.");
    }

    private static ProfessorDTO ParaDTO(Professor professor)
    {
        return new ProfessorDTO
        {
            IdProfessor = professor.IdProfessor,
            Nome = professor.Nome,
            Matricula = professor.Matricula,
            Ativo = professor.Ativo
        };
    }
    public async Task<List<ProfessorDTO>> ListarInativosAsync()
    {
        var professores = await _professorRepository.ListarInativosAsync();
        return professores.Select(ParaDTO).ToList();
    }

    public async Task ReativarAsync(int idProfessor)
    {
        var professor = await _professorRepository.ObterPorIdAsync(idProfessor)
            ?? throw new InvalidOperationException("Professor não encontrado.");

        professor.Ativo = true;
        await _professorRepository.AtualizarAsync(professor);
    }
    public async Task<SincronizacaoResultadoDTO> SincronizarAsync()
    {
        var professoresInstituicao = await _instituicaoClient.ListarProfessoresAsync();
        var resultado = new SincronizacaoResultadoDTO();

        foreach (var externo in professoresInstituicao)
        {
            var professor = await _professorRepository.ObterPorMatriculaAsync(externo.Matricula);

            if (professor == null)
            {
                if (!externo.Ativo)
                    continue; // não importa quem já saiu da instituição

                await _professorRepository.AdicionarAsync(new Professor(externo.Nome, externo.Matricula));
                resultado.Cadastrados++;
                continue;
            }

            var mudou = false;

            if (professor.Nome != externo.Nome)
            {
                professor.Nome = externo.Nome;
                resultado.Atualizados++;
                mudou = true;
            }

            if (professor.Ativo != externo.Ativo)
            {
                professor.Ativo = externo.Ativo;
                if (externo.Ativo) resultado.Reativados++;
                else resultado.Desativados++;
                mudou = true;
            }

            if (mudou)
                await _professorRepository.AtualizarAsync(professor);
        }

        return resultado;
    }
}