using MongoDB.Driver;
using SoftTechChallenge_Back.Data;

namespace SoftTechChallenge_Back.Repositories;

public class Repository<T>(DbContext db, string collectionName) : IRepository<T>
{
    private readonly IMongoCollection<T> _collection = db.Database.GetCollection<T>(collectionName);

    public async Task<List<T>> ListarAsync()
    {
        return await _collection.Find(u => true).ToListAsync();
    }

    public async Task<T> BuscarPorIdAsync(string id)
    {
        var filter = Builders<T>.Filter.Eq("Id", id);
        return await _collection.Find(filter).FirstOrDefaultAsync();
    }

    public async Task InserirAsync(T entity)
    {
        await _collection.InsertOneAsync(entity);
    }

    public async Task AtualizarAsync(string id, T entity)
    {
        var filter = Builders<T>.Filter.Eq("Id", id);
        await _collection.ReplaceOneAsync(filter, entity);
    }

    public async Task DeletarAsync(string id)
    {
        var filter = Builders<T>.Filter.Eq("Id", id);
        await _collection.DeleteOneAsync(filter);
    }
}
