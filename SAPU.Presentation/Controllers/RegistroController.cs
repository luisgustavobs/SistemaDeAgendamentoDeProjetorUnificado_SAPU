using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SAPU.Appliacation.DTOS;
using SAPU.Appliacation.Exceptions;
using SAPU.Appliacation.Extensions;
using SAPU.Appliacation.Interfaces;
using SAPU.Domain.Enum;

namespace SAPU.Presentation.Controllers;

public class RegistroController : Controller
{
    private readonly IRegistroService _registroService;
    private readonly IProfessorService _professorService;
    private readonly IProjetorService _projetorService;
    private readonly IPerifericoService _perifericoService;

    public RegistroController(
        IRegistroService registroService,
        IProfessorService professorService,
        IProjetorService projetorService,
        IPerifericoService perifericoService)
    {
        _registroService = registroService;
        _professorService = professorService;
        _projetorService = projetorService;
        _perifericoService = perifericoService;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Reservas = await _registroService.ListarReservasDeHojeAsync();
        var emAberto = await _registroService.ListarEmAbertoAsync();
        return View(emAberto);
    }

    public async Task<IActionResult> Retirar(int? idAgendamento)
    {
        var dto = new RetiradaDTO { IdAgendamento = idAgendamento };
        await CarregarFormularioAsync(dto);
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Retirar(RetiradaDTO dto)
    {
        try
        {
            await _registroService.RegistrarRetiradaAsync(dto);
            TempData["Sucesso"] = "Retirada registrada.";
            return RedirectToAction(nameof(Index));
        }
        catch (ConfirmacaoNecessariaException ex)
        {
            ViewBag.AvisoReserva = ex.Message;
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        await CarregarFormularioAsync(dto);
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Devolver(int id)
    {
        try
        {
            await _registroService.RegistrarDevolucaoAsync(id);
            TempData["Sucesso"] = "Devolução registrada.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarFormularioAsync(RetiradaDTO dto)
    {
        if (dto.IdAgendamento != null)
        {
            var reservas = await _registroService.ListarReservasDeHojeAsync();
            ViewBag.Reserva = reservas.FirstOrDefault(r => r.IdAgendamento == dto.IdAgendamento);
        }
        else
        {
            var professores = await _professorService.ListarAtivosAsync();
            ViewBag.Professores = new SelectList(professores, nameof(ProfessorDTO.IdProfessor), nameof(ProfessorDTO.Nome));
        }

        var projetores = (await _projetorService.ListarAtivosAsync())
            .Where(p => p.Estado == Estado.Disponivel)
            .Select(p => new { p.IdProjetor, Descricao = $"Projetor {p.Numero} – {p.Tipo.NomeExibicao()}" });
        ViewBag.Projetores = new SelectList(projetores, "IdProjetor", "Descricao");

        ViewBag.Perifericos = (await _perifericoService.ListarAtivosAsync())
            .Where(p => p.Estado == Estado.Disponivel)
            .ToList();
    }
}