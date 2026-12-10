using SAPU.Appliacation.DTOS;
using SAPU.Appliacation.Interfaces;
using SAPU.Domain;
using SAPU.Domain.Enum;
using SAPU.Domain.Interfaces;

namespace SAPU.Appliacation.Services;

public class AgendamentoService : IAgendamentoService
{
    private readonly IAgendamentoRepository _agendamentoRepository;
    private readonly IProfessorRepository _professorRepository;
    private readonly IProjetorRepository _projetorRepository;

    public AgendamentoService(
        IAgendamentoRepository agendamentoRepository,
        IProfessorRepository professorRepository,
        IProjetorRepository projetorRepository)
    {
        _agendamentoRepository = agendamentoRepository;
        _professorRepository = professorRepository;
        _projetorRepository = projetorRepository;
    }

    public async Task<List<AgendamentoDTO>> ListarQuinzenaAtualAsync()
    {
        var quinzena = Quinzena.Atual();
        var agendamentos = await _agendamentoRepository.ListarDaQuinzenaAsync(quinzena.Inicio);

        var posicao = 0;
        return agendamentos
            .Where(a => a.Status != StatusAgendamento.Cancelado)
            .Select(a =>
            {
                var dto = ParaDTO(a);
                if (a.Status == StatusAgendamento.EmEspera)
                    dto.PosicaoEspera = ++posicao;
                return dto;
            })
            .ToList();
    }

    public async Task<AgendamentoDTO> CriarAsync(NovoAgendamentoDTO dto)
    {
        var professor = await _professorRepository.ObterPorIdAsync(dto.IdProfessor);
        if (professor == null || !professor.Ativo)
            throw new InvalidOperationException("Selecione um professor ativo.");

        var dias = dto.Dias
            .Where(d => d.Selecionado)
            .Select(d => new DiaAgendado(d.Dia, d.HoraInicio, d.HoraFim))
            .ToList();

        var quinzena = Quinzena.Atual();
        var agendamento = new Agendamento(professor.IdProfessor, quinzena, dias);

        var confirmados = await _agendamentoRepository
            .ListarDaQuinzenaAsync(quinzena.Inicio, StatusAgendamento.Confirmado);

        var jaTemNoHorario = confirmados.Any(a =>
            a.IdProfessor == professor.IdProfessor && agendamento.DiaAgendados.Any(a.ConflitaCom));
        if (jaTemNoHorario)
            throw new InvalidOperationException("Este professor já tem um agendamento confirmado nesse horário.");

        var capacidade = await _projetorRepository.ContarDisponiveisParaAgendamentoAsync();
        if (capacidade == 0)
            throw new InvalidOperationException("Não há projetores disponíveis para agendamento.");

        if (!CabeNaLotacao(agendamento, confirmados, capacidade))
            agendamento.ColocarEmEspera();

        await _agendamentoRepository.AdicionarAsync(agendamento);
        return ParaDTO(agendamento);
    }

    public async Task<int> CancelarAsync(int idAgendamento)
    {
        var agendamento = await _agendamentoRepository.ObterPorIdAsync(idAgendamento)
            ?? throw new InvalidOperationException("Agendamento não encontrado.");

        var liberouVaga = agendamento.Status == StatusAgendamento.Confirmado;

        agendamento.Cancelar();
        await _agendamentoRepository.AtualizarAsync(agendamento);

        return liberouVaga
            ? await PromoverListaDeEsperaAsync(agendamento.DataInicio)
            : 0;
    }

    private async Task<int> PromoverListaDeEsperaAsync(DateTime inicioQuinzena)
    {
        var capacidade = await _projetorRepository.ContarDisponiveisParaAgendamentoAsync();
        var confirmados = await _agendamentoRepository.ListarDaQuinzenaAsync(inicioQuinzena, StatusAgendamento.Confirmado);
        var emEspera = await _agendamentoRepository.ListarDaQuinzenaAsync(inicioQuinzena, StatusAgendamento.EmEspera);

        var promovidos = 0;
        foreach (var candidato in emEspera)
        {
            if (!CabeNaLotacao(candidato, confirmados, capacidade))
                continue;

            candidato.Confirmar();
            await _agendamentoRepository.AtualizarAsync(candidato);
            confirmados.Add(candidato);
            promovidos++;
        }

        return promovidos;
    }

    private static bool CabeNaLotacao(Agendamento agendamento, List<Agendamento> confirmados, int capacidade)
    {
        return agendamento.DiaAgendados.All(dia =>
            confirmados.Count(a => a.ConflitaCom(dia)) < capacidade);
    }

    private static AgendamentoDTO ParaDTO(Agendamento agendamento)
    {
        return new AgendamentoDTO
        {
            IdAgendamento = agendamento.IdAgendamento,
            IdProfessor = agendamento.IdProfessor,
            NomeProfessor = agendamento.Professor?.Nome ?? string.Empty,
            DataInicio = agendamento.DataInicio,
            DataFim = agendamento.DataFim,
            Status = agendamento.Status,
            Dias = agendamento.DiaAgendados
                .OrderBy(d => ((int)d.Dia + 6) % 7)
                .Select(d => new DiaAgendadoDTO
                {
                    Selecionado = true,
                    Dia = d.Dia,
                    HoraInicio = d.HoraInicio,
                    HoraFim = d.HoraFim
                })
                .ToList()
        };
    }
}