using Microsoft.AspNetCore.Mvc;
using SAPU.Appliacation.Interfaces;
using SAPU.Appliacation.DTOS;

namespace SAPU.Presentation.Controllers;
public class ProfessorController : Controller
{
    private readonly IProfessorService _service;

    public ProfessorController(IProfessorService service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index(bool inativos = false)
    {
        var professores = inativos
            ? await _service.ListarInativosAsync()
            : await _service.ListarAtivosAsync();

        ViewBag.Inativos = inativos;
        return View(professores);
    }
    public IActionResult Cadastrar()
    {
        return View(new ProfessorDTO());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(ProfessorDTO dto)
    {
        try
        {
            await _service.CadastrarAsync(dto);
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(dto);
        }
     
    }

    public async Task<IActionResult> Editar(int id)
    {
        var professor = await _service.ObterPorIdAsync(id);
        if (professor == null)
        {
            return NotFound();
        }
        return View(professor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(ProfessorDTO dto)
    {
        try
        {
            await _service.AtualizarAsync(dto);
            return RedirectToAction(nameof(Index));
        }
        catch(InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(dto);
        }
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Desativar(int id)
    {
        try
        {
            await _service.DesativarAsync(id);
        }
        catch (InvalidOperationException ex)
        {
           TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reativar(int id)
    {
        try
        {
            await _service.ReativarAsync(id);
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index), new { inativos = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sincronizar()
    {
        try
        {
            var r = await _service.SincronizarAsync();
            TempData["Sucesso"] =
                $"Sincronizado: {r.Cadastrados} cadastrados, {r.Atualizados} atualizados, " +
                $"{r.Reativados} reativados, {r.Desativados} desativados.";
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Não foi possível conectar ao sistema da instituição.";
        }

        return RedirectToAction(nameof(Index));
    }

}
