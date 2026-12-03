using Microsoft.AspNetCore.Mvc;
using SAPU.Appliacation.Interfaces;
using SAPU.Appliacation.DTOS;

namespace SAPU.Presentation.Controllers;
public class ProfessorController : Controller
{
    // construtor
    private readonly IProfessorService _service;

    public ProfessorController(IProfessorService service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        var professores = await _service.ListarAtivosAsync();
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
        catch (Exception ex)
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
    public async Task<IActionResult> EditarFormulario(ProfessorDTO dto)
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
           TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
