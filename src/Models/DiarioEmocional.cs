using MongoDB.Bson.Serialization.Attributes;
using SoftTechChallenge_Back.Enums;

namespace SoftTechChallenge_Back.Models;

public class DiarioEmocional
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public required string UsuarioId { get; set; }
    public DateTime Data { get; set; } = DateTime.UtcNow;

    [BsonRepresentation(MongoDB.Bson.BsonType.String)]
    public Humor Humor { get; set; }
    public string? Notas { get; set; }
}
