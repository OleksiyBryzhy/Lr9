using Microsoft.EntityFrameworkCore;
using Catalog.DAL.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace Catalog.DAL.Repositories.Impl
{
    public abstract class BaseRepository<T> : IRepository<T> where T : class
    {
        protected readonly DbSet<T> _set;
        protected readonly DbContext _context;
        public BaseRepository(DbContext context)
        {
            _context = context;
            _set = context.Set<T>();
        }
        public void Create(T item) => _set.Add(item);
        public void Delete(int id) { var item = Get(id); _set.Remove(item); }
        public IEnumerable<T> Find(System.Func<T, bool> predicate) => _set.Where(predicate).ToList();
        public T Get(int id) => _set.Find(id);
        public IEnumerable<T> GetAll() => _set.ToList();
        public void Update(T item) => _context.Entry(item).State = EntityState.Modified;
    }
}