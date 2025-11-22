using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TAIA.Api.Validation;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IRepositories;
using TAIA.Domain.IServices;
using TAIA.Domain.Models.FileModels;
using TAIA.Domain.Models.Outputs;

namespace TAIA.Api.Controllers.InheritedControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimeReportsController : BaseController
    {
        private const string timeReportID = "{timeReportID}";
        private readonly string TimeReportEntityName = "Time Report";
        private readonly ITimeReportsRepository _timeReportsRepository;
        private readonly IFilesProcessingService _service;


        public TimeReportsController(ITimeReportsRepository timeReportsRepository, IFilesProcessingService service)
        {
            _timeReportsRepository = timeReportsRepository;
            _service = service;
        }

        [HttpGet(timeReportID)]
        [ProducesResponseType(typeof(TimeReportEntity), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetAsync(int timeReportID)
        {
            TimeReportEntity report = await _timeReportsRepository.GetAsync(timeReportID);
            if (report != null)
            {
                LogGetById(timeReportID, TimeReportEntityName);
                return new JsonResult(report);
            }
            LogErrorOnGetByIdNoData(timeReportID, TimeReportEntityName);
            return NotFound("no data available");
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<TimeReportEntity>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetAllAsync()
        {
            IEnumerable<TimeReportEntity> reportFiles = await _timeReportsRepository.GetAllAsync();
            if (reportFiles != null)
            {
                LogGet(TimeReportEntityName);
                return new JsonResult(reportFiles);
            }
            LogErrorOnGetNoData(TimeReportEntityName);
            return NotFound("no data available");
        }
        
        [HttpDelete(timeReportID)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> DeleteAsync(int timeReportID)
        {
            if (await _timeReportsRepository.DeleteAsync(timeReportID))
            {
                LogDelete(timeReportID, TimeReportEntityName);
                return Ok();
            }
            LogErrorOnDelete(timeReportID, TimeReportEntityName);
            return BadRequest("can't delete this entity");
        }

        [HttpPost]
        [ProducesResponseType(typeof(OperationResult<TimeReportsResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OperationResult<TimeReportsResult>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> UploadFilesAsync(
            
            [Required]
            [NotNullNotEmptyCollection]
            IEnumerable<IFormFile> file, CancellationToken cancellationToken)
        {
            OperationResult<TimeReportsResult> result;

            if(Path.GetExtension(file.FirstOrDefault()?.FileName) == ".zip")
            {
                Logger.LogInformation($"Start Processing .zip file");
                result = await _service.ProcessZippedFilesAsync(PrepareFileInfos(file), new AppUserEntity(UserEmail, null), cancellationToken);
            }
            else
            {
                Logger.LogInformation($"Start Processing common file");
                result = await _service.ProcessFilesAsync(PrepareFileInfos(file), new AppUserEntity(UserEmail, null), cancellationToken);
            }

            if (result.IsOperationOK)
            {
                Logger.LogInformation($"Processing completed");
                return Ok(result);
            }
            Logger.LogError($"Error Processing Uploaded File");
            return BadRequest(result);
        }

        private static List<BasicFileInfo> PrepareFileInfos(IEnumerable<IFormFile> uploadedFiles)
        {
            List<BasicFileInfo> fileInfos = new List<BasicFileInfo>();

            foreach (IFormFile file in uploadedFiles)
                fileInfos.Add(new BasicFileInfo(file.FileName, file.OpenReadStream()));

            return fileInfos;
        }
    }
}