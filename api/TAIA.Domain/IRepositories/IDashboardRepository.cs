using System.Collections.Generic;
using System.Threading.Tasks;
using TAIA.Domain.Models.DashboardModels;

namespace TAIA.Domain.IRepositories
{
    public interface IDashboardRepository
    {
        Task<IEnumerable<CustomerWithDocumentsModel>> GetAllCustomersWithDocumentsAsync ();
        Task<MonthlyProgressModel> GetMonthlyProgressAsync ();
    }
}