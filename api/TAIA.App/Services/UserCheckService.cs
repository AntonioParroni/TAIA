using System.Threading.Tasks;
using TAIA.Domain.IRepositories;
using TAIA.Domain.IServices;

namespace TAIA.App.Services
{
    public class UserCheckService : IUserCheckService
    {
        private readonly IAppUsersRepository _appUsersRepository;

        public UserCheckService(IAppUsersRepository appUsersRepository)
        {
            _appUsersRepository = appUsersRepository;
        }

        public Task<bool> CheckUser(string userEmail)
        {
            return _appUsersRepository.CheckUserAsync(userEmail);
        }
    }
}
