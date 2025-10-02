using Microsoft.AspNetCore.Mvc;
using SoftTechChallenge_Back.Models;
using SoftTechChallenge_Back.Repositories;
using SoftTechChallenge_Back.Services;
using SoftTechChallenge_Back.Enums;
using SoftTechChallenge_Back.DTOs;

namespace SoftTechChallenge_Back.Controllers;

[ApiController]
[Route("usuarios/{usuarioId}/diario")]
public class DiarioController(IRepository<DiarioEmocional> diarioRepo, ILoggerService logService) : ControllerBase
{
    private readonly IRepository<DiarioEmocional> _diarioRepo = diarioRepo;
    private readonly ILoggerService _logService = logService;

    [HttpPost]
    public async Task<IActionResult> AdicionarDiario(string usuarioId, [FromBody] DiarioEmocionalCreateRequest request)
    {
        var diario = new DiarioEmocional
        {
            UsuarioId = usuarioId,
            Humor = request.Humor,
            Notas = request.Notas
        };

        await _diarioRepo.InserirAsync(diario);
        await _logService.CriarLogAsync(usuarioId, "/usuarios/{usuarioId}/diario", Acoes.AdicionouItemNoDiario);

        return Ok(new { mensagem = "Diário adicionado" });
    }

    [HttpGet]
    public async Task<IActionResult> ListarDiarios(string usuarioId)
    {
        var lista = await _diarioRepo.ListarAsync();
        var usuarioDiarios = lista.Where(d => d.UsuarioId == usuarioId).ToList();
        return Ok(usuarioDiarios);
    }
}
