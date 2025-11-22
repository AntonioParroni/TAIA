using System.Collections.Generic;
using System.Threading.Tasks;
using TAIA.Domain.Entities.BaseEntities;

namespace TAIA.Domain.IRepositories
{
    public interface ITimeReportsRepository : IBaseRepository<TimeReportEntity>
    {
        Task<int> SaveCollectionAsync(List<TimeReportEntity> collection);
    }
}