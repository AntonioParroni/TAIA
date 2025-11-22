using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.Models.InfoModels;

namespace TAIA.Domain.IRepositories
{
    public interface IReportedHoursRepository : IBaseRepository<ReportedHoursEntity>
    {
        Task<IEnumerable<ReportedHoursInfo>> GetAllDataAsync(DateTime? dateStart, DateTime? dateEnd);
    }
}