using FastXBusBooking.Contexts;
using FastXBusBooking.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FastXBusBooking.Repositories
{
    public abstract class RepositoryDB<K, T> : IRepository<K, T> where T : class
    {
        protected readonly FastXDbContext _context;

        public RepositoryDB(FastXDbContext context)
        {
            _context = context;
        }

        public async Task<T> Add(T entity)
        {
            //_context.ChangeTracker.Clear();
            _context.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<T> Delete(K key)
        {
            _context.ChangeTracker.Clear();
            var obj = await GetById(key);
            _context.Remove(obj);
            await _context.SaveChangesAsync();
            return obj;
        }

        public async Task<T> Update(K key, T entity)
        {
            _context.ChangeTracker.Clear();
            var obj = await GetById(key);
            _context.Entry(obj).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public abstract Task<T> GetById(K key);
        public abstract Task<IEnumerable<T>> GetAll();
    }
}
