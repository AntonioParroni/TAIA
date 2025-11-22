using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TAIA.Api.Models.DashboardModels;
using TAIA.Domain.IRepositories;
using TAIA.Domain.Models.DashboardModels;

namespace TAIA.Api.Controllers.InheritedControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : BaseController
    {
        private readonly IDashboardRepository _dashboardRepository;
        
        private readonly string DashboardCustomerEntityName = "Dashboard Customer";
        private readonly string ProgressInfoEntityName = "Progress Info";


        public DashboardController(IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        [HttpGet("GetCustomersAndDocuments")]
        [ProducesResponseType(typeof(IEnumerable<DashboardCustomer>),StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCustomersAndDocuments(){
            var customers = await _dashboardRepository.GetAllCustomersWithDocumentsAsync();

            var result = customers.Select(x => new DashboardCustomer(
                x.CustomerID,
                x.CustomerName,
                customers.Where(customer => customer.CustomerID == x.CustomerID).Select(timesheet => new DashboardTimesheet (
                        timesheet.TimesheetName,
                        timesheet.TimesheetDate,
                        timesheet.TimesheetPeriodStart,
                        timesheet.TimesheetPeriodEnd
                )).Where(y => y.TimesheetDate != null && y.TimesheetName != null),
                customers.Where(customer => customer.CustomerID == x.CustomerID).Select(invoice => new DashboardInvoice (
                        invoice.InvoiceName,
                        invoice.InvoiceDate,
                        invoice.InvoicePeriodStart,
                        invoice.InvoicePeriodEnd
                )).Where(y => y.InvoiceDate != null && y.InvoiceName != null)
            )).GroupBy(x =>x.CustomerID).Select(x => x.FirstOrDefault());

            if (result.Any())
            {
                LogGet(DashboardCustomerEntityName);
                return new JsonResult(result);
            }
            LogErrorOnGetNoData(DashboardCustomerEntityName);
            return NotFound("no data available");
        }

        [HttpGet("GetProgressInfo")]
        [ProducesResponseType(typeof(MonthlyProgressModel),StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProgressInfo(){
             var progress = await _dashboardRepository.GetMonthlyProgressAsync();
             if (progress != null )
             {
                 LogGet(ProgressInfoEntityName);
                 return new JsonResult(progress);
             }
             LogErrorOnGetNoData(ProgressInfoEntityName);
             return NotFound("no data available");
        }
    }
}