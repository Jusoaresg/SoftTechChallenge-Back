namespace SoftTechChallenge_Back.Models;

public class Usuario
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
}
