using MongoDB.Bson.Serialization.Attributes;
using SoftTechChallenge_Back.Enums;

namespace SoftTechChallenge_Back.Models;

public class Avaliacao
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public required string UsuarioId { get; set; }

    [BsonRepresentation(MongoDB.Bson.BsonType.String)]
    public TipoAvaliacao Tipo { get; set; }
    public DateTime Data { get; set; } = DateTime.UtcNow;
    public Dictionary<string, string> Respostas { get; set; } = [];
}
