using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IRepositories;
using TAIA.Domain.IServices;
using TAIA.Domain.Models.InfoModels;
using TAIA.Domain.Models.InputModels;

namespace TAIA.Api.Controllers.InheritedControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimesheetsController : BaseController
    {
        private const string ID = "{timesheetID}";
        private readonly string TimesheetEntityName = "Timesheet";
        private readonly string TimesheetInfoEntityName = "Timesheet Info";

            
        private readonly ITimesheetsRepository _timesheetsRepository;
        private readonly IPdfGenerator _pdfGenerator;
        private readonly ITimesheetService _timeseetService;

        public TimesheetsController(
            ITimesheetsRepository repository,
            IPdfGenerator pdfGenerator,
            ITimesheetService timeseetService)
        {
            _timesheetsRepository = repository;
            _pdfGenerator = pdfGenerator;
            _timeseetService = timeseetService;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> CreateAsync(TimesheetEntity timesheet)
        {
            if (timesheet != null)
            {
                if (await _timesheetsRepository.CreateAsync(timesheet))
                {
                    LogPost(TimesheetEntityName, timesheet);
                    return Ok();
                }
                LogErrorOnPost(TimesheetEntityName, timesheet);
                return BadRequest("error on creating");
            }
            return BadRequest("model is empty");
        }

        [HttpGet(ID)]
        [ProducesResponseType(typeof(TimesheetEntity), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAsync(int timesheetID)
        {
            TimesheetEntity timesheet = await _timesheetsRepository.GetAsync(timesheetID);
            if (timesheet != null)
            {
                LogGetById(timesheetID, TimesheetEntityName);
                return Ok(timesheet);
            }
            LogErrorOnGetByIdNoData(timesheetID, TimesheetEntityName);
            return NotFound("no data available");
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<TimesheetEntity>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetAllAsync()
        {
            IEnumerable<TimesheetEntity> timesheets = await _timesheetsRepository.GetAllAsync();
            if (timesheets.Any())
            {
                LogGet(TimesheetEntityName);
                return new JsonResult(timesheets);
            }
            LogErrorOnGetNoData(TimesheetEntityName);
            return NotFound("no data avilable");
        }

        [HttpGet("GetAllData")]
        [ProducesResponseType(typeof(IEnumerable<TimesheetInfo>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetAllDataAsync()
        {
            IEnumerable<TimesheetInfo> timesheets = await _timesheetsRepository.GetAllDataAsync();
            if (timesheets.Any())
            {
                LogGet(TimesheetInfoEntityName);
                return new JsonResult(timesheets);
            }
            LogErrorOnGetNoData(TimesheetInfoEntityName);
            return NotFound("no data available");
        }

        [HttpGet("GetPdf")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> GetPdf([FromQuery] TimesheetInputPdfModel timesheetInputPdfModel)
        {
            Logger.LogInformation($"Generating a Timesheet. Request: {JsonSerializer.Serialize(timesheetInputPdfModel)}");
            var reportData = await _timeseetService.GetDataAsync(timesheetInputPdfModel);
            Logger.LogInformation($"Timesheet data retrieved. Customer: {timesheetInputPdfModel.CustomerId}");
            if (reportData != null)
            {    
                var pdfResult = await _pdfGenerator.GeneratePdfAsync(reportData);
                if (pdfResult.IsOperationOK)
                {
                    Logger.LogInformation($"Saving a Timesheet to database. Customer: {timesheetInputPdfModel.CustomerId}");
                    await _timesheetsRepository.CreateAsync(new TimesheetEntity(0, reportData.Customer. ID,pdfResult.ProcessingOutput.FileName, DateTime.Now,string.Empty, timesheetInputPdfModel.StartDate, timesheetInputPdfModel.EndDate));
                    Logger.LogInformation($"A Timesheet was successfully created. Customer: {timesheetInputPdfModel.CustomerId}");
                    
                    Logger.LogInformation("Sending PDF...");
                    return SendPdf(pdfResult);
                }
                Logger.LogWarning("Error Generating Timesheet");
                return BadRequest(pdfResult.ResultMessage);
            }

            Logger.LogError("There is no data for selected period. Customer: {customer}", timesheetInputPdfModel.CustomerId);
            return BadRequest("Event Info | Data for timesheet for selected customer isn`t available");
        }

        [HttpPut(ID)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> UpdateAsync(int timesheetID, TimesheetEntity timesheet)
        {
            if (timesheet != null)
            {
                if (await _timesheetsRepository.UpdateAsync(timesheetID, timesheet))
                {
                    LogPut(timesheetID, TimesheetEntityName, timesheet);
                    return Ok();
                }
                LogErrorOnPut(timesheetID, TimesheetEntityName, timesheet);
                return BadRequest("error on updating");
            }
            return BadRequest("model is empty");
        }
        
        [HttpDelete(ID)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> DeleteAsync(int timesheetID)
        {
            if (await _timesheetsRepository.DeleteAsync(timesheetID))
            {
                LogDelete(timesheetID, TimesheetEntityName);
                return Ok();
            }
            LogErrorOnDelete(timesheetID, TimesheetEntityName);
            return BadRequest("can't delete this entity");
        }
    }
}