using System.Collections.Generic;
using System.Threading.Tasks;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.Models.InfoModels;

namespace TAIA.Domain.IRepositories
{
    public interface ICustomersRepository : IBaseRepository<CustomerEntity>
    {
        Task<IEnumerable<CustomerInfo>> GetAllDataAsync ();
    }
}