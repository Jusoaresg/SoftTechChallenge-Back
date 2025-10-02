using SoftTechChallenge_Back.Enums;

namespace SoftTechChallenge_Back.Services;

public interface ILoggerService
{
    Task CriarLogAsync(string usuarioId, string? rota, Acoes acao);
}
