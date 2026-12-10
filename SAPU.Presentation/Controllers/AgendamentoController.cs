using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SAPU.Appliacation.DTOS;
using SAPU.Appliacation.Interfaces;
using SAPU.Domain;
using SAPU.Domain.Enum;

namespace SAPU.Presentation.Controllers;

public class AgendamentoController : Controller
{
    private readonly IAgendamentoService _agendamentoService;
    private readonly IProfessorService _professorService;

    public AgendamentoController(IAgendamentoService agendamentoService, IProfessorService professorService)
    {
        _agendamentoService = agendamentoService;
        _professorService = professorService;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Quinzena = Quinzena.Atual().Descricao;
        var agendamentos = await _agendamentoService.ListarQuinzenaAtualAsync();
        return View(agendamentos);
    }

    public async Task<IActionResult> Novo()
    {
        await CarregarFormularioAsync();
        return View(NovoAgendamentoDTO.ComDiasDaSemana());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Novo(NovoAgendamentoDTO dto)
    {
        try
        {
            var agendamento = await _agendamentoService.CriarAsync(dto);

            if (agendamento.Status == StatusAgendamento.EmEspera)
                TempData["Aviso"] = "Não há projetor livre em pelo menos um dos horários. " +
                                    "O agendamento entrou na lista de espera e será confirmado automaticamente se houver um cancelamento.";
            else
                TempData["Sucesso"] = "Agendamento confirmado.";

            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarFormularioAsync();
            return View(dto);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancelar(int id)
    {
        try
        {
            var promovidos = await _agendamentoService.CancelarAsync(id);
            TempData["Sucesso"] = promovidos > 0
                ? $"Agendamento cancelado. {promovidos} agendamento(s) da lista de espera foram confirmados."
                : "Agendamento cancelado.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarFormularioAsync()
    {
        var professores = await _professorService.ListarAtivosAsync();
        ViewBag.Professores = new SelectList(professores, nameof(ProfessorDTO.IdProfessor), nameof(ProfessorDTO.Nome));
        ViewBag.Quinzena = Quinzena.Atual().Descricao;
    }
}