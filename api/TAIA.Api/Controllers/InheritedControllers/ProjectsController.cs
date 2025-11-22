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
    public class ProjectsController : BaseController
    {
        private const string ID = "{projectID}";
        private readonly string ProjectEntityName = "Project";
        private readonly string ProjectInfoEntityName = "Project Info";
        private readonly IProjectsRepository _projectsRepository;

        public ProjectsController(IProjectsRepository repository)
        {
            _projectsRepository = repository;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> CreateAsync(ProjectEntity project)
        {
            if (project != null)
            {
                if (await _projectsRepository.CreateAsync(project))
                {
                    LogPost(ProjectEntityName, project);
                    return Ok();
                }
                LogErrorOnPost(ProjectEntityName, project);
                return BadRequest("error on creating");
            }
            return BadRequest("model is empty");
        }

        [HttpGet(ID)]
        [ProducesResponseType(typeof(ProjectEntity), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAsync(int projectID)
        {
            ProjectEntity project = await _projectsRepository.GetAsync(projectID);
            if(project != null)
            {
                LogGetById(projectID, ProjectEntityName);
                return Ok(project);
            }
            LogErrorOnGetByIdNoData(projectID, ProjectEntityName);
            return NotFound("no data avilable");
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ProjectEntity>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAsync()
        {
            IEnumerable<ProjectEntity> projects = await _projectsRepository.GetAllAsync();
            if (projects.Any())
            {
                LogGet(ProjectEntityName);
                return new JsonResult(projects);
            }
            LogErrorOnGetNoData(ProjectEntityName);
            return NotFound("no data available");
        }
        
        [HttpGet("GetAllData")]
        [ProducesResponseType(typeof(IEnumerable<ProjectInfo>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllDataAsync()
        {
            IEnumerable<ProjectInfo> projectsInfo = await _projectsRepository.GetAllDataAsync();
            if (projectsInfo.Any())
            {
                LogGet(ProjectInfoEntityName);
                return new JsonResult(projectsInfo);
            }
            LogErrorOnGetNoData(ProjectInfoEntityName);
            return NotFound("no data available");
        }

        [HttpPut(ID)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> UpdateAsync(int projectID, ProjectEntity project)
        {
            if (project != null)
            {
                if (await _projectsRepository.UpdateAsync(projectID, project))
                {
                    LogPut(projectID, ProjectEntityName, project);
                    return Ok();
                }
                LogErrorOnPut(projectID, ProjectEntityName, project);
                return BadRequest("error on updating");
            }
            return BadRequest("model is empty");
        }
        
        [HttpDelete(ID)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> DeleteAsync(int projectID)
        {
            if (await _projectsRepository.DeleteAsync(projectID))
            {
                LogDelete(projectID, ProjectEntityName);
                return Ok();
            }
            LogErrorOnDelete(projectID, ProjectEntityName);
            return BadRequest("can't delete this entity");
        }
    }
}