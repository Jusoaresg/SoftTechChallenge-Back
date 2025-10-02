using MongoDB.Bson.Serialization.Attributes;
using SoftTechChallenge_Back.Enums;

public class Log
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string? UsuarioId { get; set; }
    public string? Rota { get; set; }

    [BsonRepresentation(MongoDB.Bson.BsonType.String)]
    public Acoes Acao { get; set; }
    public DateTime Data { get; set; } = DateTime.UtcNow;
}
