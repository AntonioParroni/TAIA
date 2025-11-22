using System.Collections.Generic;
using System.Threading.Tasks;
using TAIA.Domain.Models;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.Models.InfoModels;

namespace TAIA.Domain.IRepositories
{
    public interface IPeopleRepository : IBaseRepository<PersonEntity>
    {
        Task<PersonEntity> GetByPersonNameAsync(string personName);
        Task<int> CreateAndGetIdAsync(PersonEntity person);
        Task<IEnumerable<PersonInfo>> GetAllDataAsync ();
    }
}