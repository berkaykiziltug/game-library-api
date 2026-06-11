using GameLibrary.Application.Interfaces;
using GameLibrary.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;


namespace GameLibrary.Persistence.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {

        private readonly AppDbContext _context;
        private readonly DbSet<T> _table;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _table = _context.Set<T>();
        }
        public async Task AddAsync(T entity)
        {
             await _table.AddAsync(entity);
        }

        public void Delete(T entity)
        {
            _table.Remove(entity);
        }

        public async Task<List<T>> GetAllAsync(Func<IQueryable<T>, IQueryable<T>> include)
        {
            if (include != null) {
                IQueryable<T> query = _table;
                query = include(query);
                return await query.ToListAsync();
            }
            return await _table.ToListAsync();
        }

        public async Task<T?> GetByIdAsync(Guid id, Func<IQueryable<T>, IQueryable<T>> include)
        {
            if(include != null)
            {
                IQueryable<T> query = _table;
                //Basically call the Include method on query so we can get the related (navigation) property included in our query.
                query = include(query);
                //Added the Include to query. Now what to return?
                return await query.FirstOrDefaultAsync(x=> EF.Property<Guid>(x ,"Id") == id);
            }
            return await _table.FindAsync(id);
        }

        public Task<int> SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }

        public void Update(T entity)
        {
            _table.Update(entity);
        }
    }
}
