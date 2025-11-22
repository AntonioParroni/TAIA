using System.Threading.Tasks;
using TAIA.Domain.IServices;
using TAIA.Domain.IRepositories;
using TAIA.Domain.Models.FileModels;
using System.Linq;
using TAIA.Domain.Models.InputModels;

namespace TAIA.App.Services
{
    public class TimesheetService : ITimesheetService
    {    
        private readonly ICustomersRepository _customerRepository;
        private readonly ITimesheetsRepository _timesheetsRepository;

        public TimesheetService(ICustomersRepository customerRepository, ITimesheetsRepository timesheetsRepository)
        {
            _customerRepository = customerRepository;
            _timesheetsRepository = timesheetsRepository;
        }

        public async Task<TimesheetFileModel> GetDataAsync(TimesheetInputPdfModel timesheetInputPdfModel) 
        {
            var timesheetServices = (await _timesheetsRepository.GetTimesheetServices(timesheetInputPdfModel.CustomerId, timesheetInputPdfModel.StartDate, timesheetInputPdfModel.EndDate)).ToList();
            if (timesheetServices.Count > 0)
            {
                var customer = await _customerRepository.GetAsync(timesheetInputPdfModel.CustomerId);
                var timesheetNumber = await _timesheetsRepository.GetNextTimesheetNumber(timesheetInputPdfModel.CustomerId);
                return new TimesheetFileModel(timesheetServices, timesheetInputPdfModel.StartDate, timesheetInputPdfModel.EndDate, customer, timesheetNumber);
            }
            else
            {
                return null;
            }
        }
    }
}