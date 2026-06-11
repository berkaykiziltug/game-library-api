using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLibrary.Application.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync(Func<IQueryable<T>,IQueryable<T>>? include =null);
        Task<T?> GetByIdAsync(Guid id, Func<IQueryable<T>, IQueryable<T>>? include =null);
        Task AddAsync(T entity);
        void Update(T entity);  
        void Delete(T entity);
        Task<int> SaveChangesAsync();

    }
}
