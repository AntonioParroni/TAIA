using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.Models.FileModels;
using TAIA.Domain.Models.InfoModels;

namespace TAIA.Domain.IRepositories
{
    public interface ITimesheetsRepository : IBaseRepository<TimesheetEntity>
    {
        Task<IEnumerable<TimesheetServiceModel>> GetTimesheetServices(int customerId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<TimesheetInfo>> GetAllDataAsync ();
        Task<int> GetNextTimesheetNumber(int customerId);
    }
}