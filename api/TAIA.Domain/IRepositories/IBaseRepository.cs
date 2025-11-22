using System.Collections.Generic;
using System.Threading.Tasks;
using TAIA.Domain.Entities;

namespace TAIA.Domain.IRepositories
{
    public interface IBaseRepository<TEntity> where TEntity : BaseEntity
    {
        Task<bool> CreateAsync(TEntity entity);
        Task<bool> DeleteAsync(int id);
        Task<TEntity> GetAsync(int id);
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<bool> UpdateAsync(int id, TEntity entity);
    }
}