using Microsoft.EntityFrameworkCore;

namespace g2soir2026.Infra
{
    // Implémentation générique du DAO basée sur Entity Framework Core.
    public class DaoImpl<T> : IDao<T> where T : class
    {
        private readonly MyContext _context;
        private readonly DbSet<T> _set;

        public DaoImpl(MyContext context)
        {
            _context = context;
            _set = context.Set<T>();
        }

        public async Task<List<T>> FindAll()
        {
            return await _set.ToListAsync();
        }

        public async Task<T?> FindById(int id)
        {
            return await _set.FindAsync(id);
        }

        public async Task<T> Save(T entity)
        {
            _set.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<T?> Update(int id, T entity)
        {
            var existing = await _set.FindAsync(id);
            if (existing == null)
            {
                return null;
            }

            // Copie les valeurs scalaires de l'entité reçue vers l'entité suivie.
            _context.Entry(existing).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> Delete(int id)
        {
            var existing = await _set.FindAsync(id);
            if (existing == null)
            {
                return false;
            }

            _set.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
