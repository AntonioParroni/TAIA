using System.Collections.Generic;
using System.Threading.Tasks;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.Models.InfoModels;

namespace TAIA.Domain.IRepositories
{
    public interface IProjectsRepository : IBaseRepository<ProjectEntity>
    {
        Task<ProjectEntity> GetByAgreementTypeAsync(string agreementType);
        Task<IEnumerable<ProjectInfo>> GetAllDataAsync();
    }
}