using System.Collections.Generic;
using System.Threading.Tasks;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.Models;

namespace TAIA.Domain.IRepositories
{
    public interface IPeopleAndProjectsRepository : IBaseRepository<PersonAndProjectEntity>
    {
        Task<bool> UpdateCollection(int personID ,IEnumerable<PersonAndProjectEntity> collection);
    }
}