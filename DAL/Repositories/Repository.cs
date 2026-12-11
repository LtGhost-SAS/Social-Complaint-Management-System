using CCMS.DAL.Data;
using CCMS.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CCMS.DAL.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }
        // public T GetById(int id)
        // {
        //     return _dbSet.Find(id);
        // }
        public T GetById(int id, params string[] includes)
        {
            IQueryable<T> query = _dbSet;

            foreach (string include in includes)
            {
                query = query.Include(include);
            }

            var primaryKey = _context.Model
                .FindEntityType(typeof(T))!
                .FindPrimaryKey()!
                .Properties
                .First();

            return query.FirstOrDefault(e =>
                EF.Property<int>(e, primaryKey.Name) == id);
        }

        public List<T> GetAll(params string[] includes)
        {
            IQueryable<T> query = _dbSet;

            foreach (string include in includes)
            {
                query = query.Include(include);
            }

            return query.ToList();
        }

        public void Add(T entity)
        {
            _dbSet.Add(entity);
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }
        
        public void Save()
        {
            _context.SaveChanges();
        }
    }
}