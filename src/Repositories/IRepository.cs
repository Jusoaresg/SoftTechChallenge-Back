namespace SoftTechChallenge_Back.Repositories;

public interface IRepository<T>
{
    Task<List<T>> ListarAsync();
    Task<T> BuscarPorIdAsync(string id);
    Task InserirAsync(T entity);
    Task AtualizarAsync(string id, T entity);
    Task DeletarAsync(string id);
}
