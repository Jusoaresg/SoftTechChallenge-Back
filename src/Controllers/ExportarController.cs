using Microsoft.AspNetCore.Mvc;
using SoftTechChallenge_Back.Models;
using SoftTechChallenge_Back.Repositories;
using SoftTechChallenge_Back.Services;
using SoftTechChallenge_Back.Enums;
using System.Text;

namespace SoftTechChallenge_Back.Controllers;

[ApiController]
[Route("exportar/")]
public class ExportarController(IRepository<Avaliacao> avaliacaoRepo, ILoggerService logService) : ControllerBase
{
    private readonly IRepository<Avaliacao> _avaliacaoRepo = avaliacaoRepo;
    private readonly ILoggerService _logService = logService;


    [HttpGet("avaliacoes")]
    public async Task<IActionResult> ExportarAvaliacoes(string usuarioId, int ultimosDias = 7)
    {
        var lista = await _avaliacaoRepo.ListarAsync();
        var usuarioDiarios = lista
            .Where(d => d.UsuarioId == usuarioId && d.Data >= DateTime.UtcNow.AddDays(-ultimosDias))
            .ToList();

        var csv = new StringBuilder();
        csv.AppendLine("Data,Humor,Notas");
        foreach (var d in usuarioDiarios)
        {
            var respostasStr = string.Join(";", d.Respostas.Select(r => $"{r.Key}={r.Value}"));
            csv.AppendLine($"{d.Data},{respostasStr},{d.Tipo}");
        }

        await _logService.CriarLogAsync(usuarioId, "/exportar/avaliacoes", Acoes.ExportouDados);
        return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv; charset=utf-8", "avaliacoes.csv");

    }
}
