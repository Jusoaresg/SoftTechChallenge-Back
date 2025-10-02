namespace SoftTechChallenge_Back.DTOs;

public class AvaliacaoCreateRequest
{
    public required string UsuarioId { get; set; }
    public Dictionary<string, string> Respostas { get; set; } = [];
}
