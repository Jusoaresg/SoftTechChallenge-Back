using Microsoft.AspNetCore.Mvc;
using SoftTechChallenge_Back.Models;
using SoftTechChallenge_Back.Repositories;
using SoftTechChallenge_Back.Services;
using SoftTechChallenge_Back.Enums;
using SoftTechChallenge_Back.DTOs;

namespace SoftTechChallenge_Back.Controllers;

[ApiController]
[Route("usuarios/{usuarioId}/avaliacoes")]
public class AvaliacaoController(IRepository<Avaliacao> avaliacaoRepo, ILoggerService logService) : ControllerBase
{
    private readonly IRepository<Avaliacao> _avaliacaoRepo = avaliacaoRepo;
    private readonly ILoggerService _logService = logService;

    [HttpPost("diaria")]
    public async Task<IActionResult> AdicionarDiaria([FromBody] AvaliacaoCreateRequest request)
    {
        var avaliacao = new Avaliacao
        {
            UsuarioId = request.UsuarioId,
            Tipo = TipoAvaliacao.Diaria,
            Respostas = request.Respostas
        };

        await _avaliacaoRepo.InserirAsync(avaliacao);
        await _logService.CriarLogAsync(request.UsuarioId, "/usuarios/{usuarioId}/avaliacoes/diaria", Acoes.RespondeuPerguntas);

        return Ok(new { mensagem = "Avaliação diária registrada" });
    }

    [HttpPost("mensal")]
    public async Task<IActionResult> AdicionarMensal([FromBody] AvaliacaoCreateRequest request)
    {
        var avaliacao = new Avaliacao
        {
            UsuarioId = request.UsuarioId,
            Tipo = TipoAvaliacao.Mensal,
            Respostas = request.Respostas
        };

        await _avaliacaoRepo.InserirAsync(avaliacao);
        await _logService.CriarLogAsync(request.UsuarioId, "/usuarios/{usuarioId}/avaliacoes/mensal", Acoes.RespondeuPerguntas);

        return Ok(new { mensagem = "Avaliação mensal registrada" });
    }

    [HttpGet("resumo")]
    public async Task<IActionResult> ResumoMensal(string usuarioId)
    {
        var lista = await _avaliacaoRepo.ListarAsync();
        var usuarioAvaliacoes = lista.Where(a => a.UsuarioId == usuarioId && a.Tipo == TipoAvaliacao.Mensal).ToList();
        return Ok(usuarioAvaliacoes);
    }
}
