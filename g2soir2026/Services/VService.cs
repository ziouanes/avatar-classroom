using g2soir2026.Infra;

namespace g2soir2026.Services
{
    // Implémentation générique du service : délègue au DAO.
    public class VService<T> : IServices<T> where T : class
    {
        private readonly IDao<T> _dao;

        public VService(IDao<T> dao)
        {
            _dao = dao;
        }

        public Task<List<T>> GetAll() => _dao.FindAll();

        public Task<T?> GetById(int id) => _dao.FindById(id);

        public Task<T> Create(T entity) => _dao.Save(entity);

        public Task<T?> Update(int id, T entity) => _dao.Update(id, entity);

        public Task<bool> Delete(int id) => _dao.Delete(id);
    }
}
