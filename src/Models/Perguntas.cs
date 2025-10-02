using MongoDB.Bson.Serialization.Attributes;
using SoftTechChallenge_Back.Enums;

namespace SoftTechChallenge_Back.Models;

public class Perguntas
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public required string Text { get; set; }

    [BsonRepresentation(MongoDB.Bson.BsonType.String)]
    public required TipoAvaliacao Tipo { get; set; }
}
