using System.Collections.Generic;
using System.Threading.Tasks;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.Models.InfoModels;

namespace TAIA.Domain.IRepositories
{
    public interface ICustomerRateCardsRepository: IBaseRepository<CustomerRateCardEntity>
    {
        Task<IEnumerable<CustomerRateCardInfo>> GetAllDataAsync ();
    }
}