using System.Threading.Tasks;

namespace TAIA.Domain.IServices
{
    public interface IUserCheckService
    {
        Task<bool> CheckUser(string userEmail);
    }
}