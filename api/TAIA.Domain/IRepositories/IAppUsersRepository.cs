using System.Collections.Generic;
using System.Threading.Tasks;
using TAIA.Domain.Entities.BaseEntities;

namespace TAIA.Domain.IRepositories
{
    public interface IAppUsersRepository
    {
        Task<bool> CreateAsync(AppUserEntity user);
        Task<bool> DeleteAsync(string login);
        Task<AppUserEntity> GetAsync(string login);
        Task<IEnumerable<AppUserEntity>> GetAllAsync();
        Task<bool> UpdateAsync(string login, AppUserEntity user);
        Task<bool> CheckUserAsync(string login);
    }
}