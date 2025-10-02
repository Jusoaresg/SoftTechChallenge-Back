using MongoDB.Driver;
using SoftTechChallenge_Back.Data;
using SoftTechChallenge_Back.Enums;

namespace SoftTechChallenge_Back.Services
{
    public class LoggerService(DbContext _db) : ILoggerService
    {
        private readonly IMongoCollection<Log> _logsCollection = _db.Logs;

        public async Task CriarLogAsync(string usuarioId, string? rota, Acoes acao)
        {
            var log = new Log
            {
                UsuarioId = usuarioId,
                Rota = rota,
                Acao = acao,
                Data = DateTime.UtcNow
            };

            await _logsCollection.InsertOneAsync(log);
        }
    }
}

