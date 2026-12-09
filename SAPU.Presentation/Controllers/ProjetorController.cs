using Microsoft.AspNetCore.Mvc;
using SAPU.Appliacation.DTOS;
using SAPU.Appliacation.Interfaces;

namespace SAPU.Presentation.Controllers;

public class ProjetorController : Controller
{
    private readonly IProjetorService _service;

    public ProjetorController(IProjetorService service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index(bool inativos = false)
    {
        var projetores = inativos
            ? await _service.ListarInativosAsync()
            : await _service.ListarAtivosAsync();

        ViewBag.Inativos = inativos;
        return View(projetores);
    }

    public IActionResult Cadastrar()
    {
        return View(new ProjetorDTO());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(ProjetorDTO dto)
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
        var projetor = await _service.ObterPorIdAsync(id);
        if (projetor == null)
            return NotFound();

        return View(projetor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(ProjetorDTO dto)
    {
        try
        {
            await _service.AtualizarAsync(dto);
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(dto);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Desativar(int id) =>
        ExecutarEVoltar(() => _service.DesativarAsync(id));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Reativar(int id) =>
        ExecutarEVoltar(() => _service.ReativarAsync(id), inativos: true);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> EnviarParaManutencao(int id) =>
        ExecutarEVoltar(() => _service.EnviarParaManutencaoAsync(id));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> LiberarDaManutencao(int id) =>
        ExecutarEVoltar(() => _service.LiberarDaManutencaoAsync(id));

    private async Task<IActionResult> ExecutarEVoltar(Func<Task> acao, bool inativos = false)
    {
        try
        {
            await acao();
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index), new { inativos });
    }
}