namespace g2soir2026.Infra
{
    // Contrat d'accès aux données générique (Data Access Object).
    public interface IDao<T> where T : class
    {
        Task<List<T>> FindAll();

        Task<T?> FindById(int id);

        Task<T> Save(T entity);

        Task<T?> Update(int id, T entity);

        Task<bool> Delete(int id);
    }
}
