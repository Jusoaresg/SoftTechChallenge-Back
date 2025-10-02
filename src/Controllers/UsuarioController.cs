using Microsoft.AspNetCore.Mvc;
using SoftTechChallenge_Back.Models;
using SoftTechChallenge_Back.Repositories;
using SoftTechChallenge_Back.Services;
using SoftTechChallenge_Back.Enums;

namespace SoftTechChallenge_Back.Controllers;

[ApiController]
[Route("usuarios/")]
public class UsuarioController(IRepository<Usuario> usuarioRepo, ILoggerService logService) : ControllerBase
{
    private readonly IRepository<Usuario> _usuarioRepo = usuarioRepo;
    private readonly ILoggerService _logService = logService;

    [HttpPost("criar")]
    public async Task<IActionResult> CriarUsuario()
    {
        var usuario = new Usuario();
        await _usuarioRepo.InserirAsync(usuario);

        await _logService.CriarLogAsync(usuario.Id, "/usuarios", Acoes.CriouUsuario);

        return Ok(usuario);
    }
}
