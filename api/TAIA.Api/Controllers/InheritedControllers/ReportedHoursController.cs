using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IRepositories;
using TAIA.Domain.Models.InfoModels;

namespace TAIA.Api.Controllers.InheritedControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportedHoursController : BaseController
    {
        private const string ID = "{reportID}";
        private readonly string ReportedHoursEntityName = "Reported Hours";
        private readonly string ReportedHoursInfoEntityName = "Reported Hours Info";

        private readonly IReportedHoursRepository _reportedHoursRepository;


        public ReportedHoursController(IReportedHoursRepository reportedHoursRepository)
        {
            _reportedHoursRepository = reportedHoursRepository;
        }

        [HttpGet(ID)]
        [ProducesResponseType(typeof(ReportedHoursEntity), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetAsync(int reportID)
        {
            ReportedHoursEntity report = await _reportedHoursRepository.GetAsync(reportID);
            if (report != null)
            {
                LogGetById(reportID, ReportedHoursEntityName);
                return new JsonResult(report);
            }
            LogErrorOnGetByIdNoData(reportID, ReportedHoursEntityName);
            return NotFound("no data available");
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ReportedHoursEntity>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetAllAsync()
        {
            IEnumerable<ReportedHoursEntity> reports = await _reportedHoursRepository.GetAllAsync();
            if (reports.Any())
            {
                LogGet(ReportedHoursEntityName);
                return new JsonResult(reports);
            }
            LogErrorOnGetNoData(ReportedHoursEntityName);
            return NotFound("no data available");
        }

        [HttpGet("GetAllData")]
        [ProducesResponseType(typeof(IEnumerable<ReportedHoursInfo>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetAllDataAsync([FromQuery] DateTime? dateStart,[FromQuery] DateTime? dateEnd)
        {
            IEnumerable<ReportedHoursInfo> reportedHours = await _reportedHoursRepository.GetAllDataAsync(dateStart, dateEnd);
            if (reportedHours.Any())
            {
                LogGet(ReportedHoursInfoEntityName);
                return new JsonResult(reportedHours);
            }
            LogErrorOnGetNoData(ReportedHoursInfoEntityName);
            return NotFound("no data available");
        }

        [HttpPut(ID)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> UpdateAsync(int reportID, ReportedHoursEntity report)
        {
            if (report != null)
            {
                if (await _reportedHoursRepository.UpdateAsync(reportID, report))
                {
                    LogPut(reportID, ReportedHoursEntityName, report);
                    return Ok();
                }
                LogErrorOnPut(reportID, ReportedHoursEntityName, report);
                return BadRequest("error on updating");
            }
            return BadRequest("model is empty");
        }

        [HttpDelete(ID)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> DeleteAsync(int reportID)
        {
            if (await _reportedHoursRepository.DeleteAsync(reportID))
            {
                LogDelete(reportID, ReportedHoursEntityName);
                return Ok();
            }
            LogErrorOnDelete(reportID, ReportedHoursEntityName);
            return BadRequest("can't delete this entity");
        }
    }
}