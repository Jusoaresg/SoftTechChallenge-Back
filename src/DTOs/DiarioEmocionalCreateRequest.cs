using MongoDB.Bson.Serialization.Attributes;
using SoftTechChallenge_Back.Enums;

namespace SoftTechChallenge_Back.DTOs;

public class DiarioEmocionalCreateRequest
{
    public required string UsuarioId { get; set; }

    [BsonRepresentation(MongoDB.Bson.BsonType.String)]
    public required Humor Humor { get; set; }
    public string? Notas { get; set; }
}
