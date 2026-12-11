using SAPU.Appliacation.DTOS;
using SAPU.Appliacation.Exceptions;
using SAPU.Appliacation.Extensions;
using SAPU.Appliacation.Interfaces;
using SAPU.Domain;
using SAPU.Domain.Enum;
using SAPU.Domain.Interfaces;

namespace SAPU.Appliacation.Services;

public class RegistroService : IRegistroService
{
    private const int JanelaAvisoEmHoras = 2;

    private readonly IRegistroRepository _registroRepository;
    private readonly IAgendamentoRepository _agendamentoRepository;
    private readonly IProfessorRepository _professorRepository;
    private readonly IProjetorRepository _projetorRepository;
    private readonly IPerifericoRepository _perifericoRepository;

    public RegistroService(
        IRegistroRepository registroRepository,
        IAgendamentoRepository agendamentoRepository,
        IProfessorRepository professorRepository,
        IProjetorRepository projetorRepository,
        IPerifericoRepository perifericoRepository)
    {
        _registroRepository = registroRepository;
        _agendamentoRepository = agendamentoRepository;
        _professorRepository = professorRepository;
        _projetorRepository = projetorRepository;
        _perifericoRepository = perifericoRepository;
    }

    public async Task<List<ReservaDoDiaDTO>> ListarReservasDeHojeAsync()
    {
        var hoje = DateTime.Today;
        var quinzena = Quinzena.De(hoje);

        var confirmados = await _agendamentoRepository
            .ListarDaQuinzenaAsync(quinzena.Inicio, StatusAgendamento.Confirmado);

        var registrosDeHoje = await _registroRepository.ListarDoDiaAsync(hoje);
        var jaRetirados = registrosDeHoje
            .Where(r => r.IdAgendamento != null)
            .Select(r => r.IdAgendamento!.Value)
            .ToHashSet();

        return confirmados
            .SelectMany(a => a.DiaAgendados
                .Where(d => d.Dia == hoje.DayOfWeek)
                .Select(d => new ReservaDoDiaDTO
                {
                    IdAgendamento = a.IdAgendamento,
                    IdProfessor = a.IdProfessor,
                    NomeProfessor = a.Professor.Nome,
                    HoraInicio = d.HoraInicio,
                    HoraFim = d.HoraFim,
                    JaRetirado = jaRetirados.Contains(a.IdAgendamento)
                }))
            .OrderBy(r => r.HoraInicio)
            .ToList();
    }

    public async Task<List<RegistroDTO>> ListarEmAbertoAsync()
    {
        var registros = await _registroRepository.ListarEmAbertoAsync();
        return registros.Select(ParaDTO).ToList();
    }

    public async Task RegistrarRetiradaAsync(RetiradaDTO dto)
    {
        int idProfessor;

        if (dto.IdAgendamento != null)
        {
            var reservas = await ListarReservasDeHojeAsync();
            var reserva = reservas.FirstOrDefault(r => r.IdAgendamento == dto.IdAgendamento)
                ?? throw new InvalidOperationException("Este agendamento não tem reserva para hoje.");

            if (reserva.JaRetirado)
                throw new InvalidOperationException("A retirada deste agendamento já foi registrada hoje.");

            idProfessor = reserva.IdProfessor;
        }
        else
        {
            var professor = await _professorRepository.ObterPorIdAsync(dto.IdProfessor);
            if (professor == null || !professor.Ativo)
                throw new InvalidOperationException("Selecione um professor ativo.");

            idProfessor = professor.IdProfessor;

            if (!dto.ConfirmarMesmoAssim)
            {
                var semProjetor = await ContarReservasQueFicariamSemProjetorAsync();
                if (semProjetor > 0)
                    throw new ConfirmacaoNecessariaException(
                        $"Há {semProjetor} reserva(s) nas próximas {JanelaAvisoEmHoras} horas " +
                        "que podem ficar sem projetor se esta retirada for feita.");
            }
        }

        var projetor = await _projetorRepository.ObterPorIdAsync(dto.IdProjetor)
            ?? throw new InvalidOperationException("Selecione um projetor.");

        var perifericos = new List<Periferico>();
        foreach (var idPeriferico in dto.IdsPerifericos.Distinct())
        {
            var periferico = await _perifericoRepository.ObterPorIdAsync(idPeriferico)
                ?? throw new InvalidOperationException("Periférico não encontrado.");
            perifericos.Add(periferico);
        }

        var registro = new Registro(idProfessor, projetor, perifericos, dto.Sala, dto.IdAgendamento);
        await _registroRepository.AdicionarAsync(registro);
    }

    public async Task RegistrarDevolucaoAsync(int idRegistro)
    {
        var registro = await _registroRepository.ObterPorIdAsync(idRegistro)
            ?? throw new InvalidOperationException("Registro não encontrado.");

        registro.Devolver();
        await _registroRepository.AtualizarAsync(registro);
    }

    private async Task<int> ContarReservasQueFicariamSemProjetorAsync()
    {
        var agora = TimeOnly.FromDateTime(DateTime.Now);
        var limite = agora.AddHours(JanelaAvisoEmHoras);

        var reservas = await ListarReservasDeHojeAsync();
        var proximas = reservas.Count(r =>
            !r.JaRetirado && r.HoraFim > agora && r.HoraInicio <= limite);

        var disponiveis = (await _projetorRepository.ListarPorEstadoAsync(Estado.Disponivel)).Count;
        var sobrariamDepoisDaRetirada = disponiveis - 1;

        return Math.Max(0, proximas - sobrariamDepoisDaRetirada);
    }

    private static RegistroDTO ParaDTO(Registro registro)
    {
        return new RegistroDTO
        {
            IdRegistro = registro.IdRegistro,
            NomeProfessor = registro.Professor?.Nome ?? string.Empty,
            NumeroProjetor = registro.Projetor?.Numero ?? 0,
            Sala = registro.Sala,
            HorarioRetirada = registro.HorarioRetirada,
            HorarioDevolucao = registro.HorarioDevolucao,
            Avulso = registro.IdAgendamento == null,
            Perifericos = registro.RegistroPerifericos
                .Select(rp => $"{rp.Periferico.Tipo.NomeExibicao()} {rp.Periferico.Numero}")
                .ToList()
        };
    }
}
