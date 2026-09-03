using System;
using System.Collections.Generic;
using System.Text;

namespace FitLog.Domain.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(string id);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync (T entity);
        void Update(T entity);
        void Delete(T entity);

    }
}
