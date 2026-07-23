namespace g2soir2026.Services
{
    // Contrat métier générique exposé aux contrôleurs.
    public interface IServices<T> where T : class
    {
        Task<List<T>> GetAll();

        Task<T?> GetById(int id);

        Task<T> Create(T entity);

        Task<T?> Update(int id, T entity);

        Task<bool> Delete(int id);
    }
}
