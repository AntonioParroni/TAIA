using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TAIA.Api.Models;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IRepositories;
using TAIA.Domain.Models.InfoModels;

namespace TAIA.Api.Controllers.InheritedControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeopleController : BaseController
    {
        private const string ID = "{personID}";
        private readonly IPeopleRepository _peopleRepository;
        private readonly IPeopleAndProjectsRepository _peopleAndProjectsRepository;
        private readonly IMapper _mapper;
        private readonly string PersonEntityName = "Person";
        private readonly string AllPeopleProjectsEntityName = "All People & Projects";

        public PeopleController(IPeopleAndProjectsRepository peopleAndProjectsRepository, IPeopleRepository peopleRepository, IMapper mapper)
        {
            _peopleRepository = peopleRepository;
            _peopleAndProjectsRepository = peopleAndProjectsRepository;
            _mapper = mapper;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> CreateAsync(PersonModel entity)
        {
            if(entity != null)
            {
                var person = _mapper.Map<PersonModel,PersonEntity>(entity);
                var id = await _peopleRepository.CreateAndGetIdAsync(person);
                if (id != 0)
                {
                    LogPost(PersonEntityName, entity);
                    return Ok(id);
                }
                LogErrorOnPost(PersonEntityName, entity);
                return BadRequest("error on creating");
            }
            return BadRequest("model is empty");
        }

        [HttpGet(ID)]
        [ProducesResponseType(typeof(PersonModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAsync(int personID)
        {
            PersonEntity person = await _peopleRepository.GetAsync(personID);
            if(person != null)
            {
                PersonModel mappedPerson = _mapper.Map<PersonEntity,PersonModel>(person);
                LogGetById(personID, PersonEntityName);
                return Ok(mappedPerson); 
            }
            LogErrorOnGetByIdNoData(personID, PersonEntityName);
            return NotFound("no data available");
        }

        [HttpGet("GetAllData")]
        [ProducesResponseType(typeof(IEnumerable<AllPersonProjects>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllDataAsync()
        {
            IEnumerable<PersonInfo> people = await _peopleRepository.GetAllDataAsync();
            IEnumerable<AllPersonProjects> peopleVsProjects =  
                people.Select(x => new AllPersonProjects(
                    x.ID,
                    x.PersonName,
                    x.PositionName,
                    x.PositionID,
                    people.Where(person => person.ID == x.ID)
                          .Select(project => new ProjectForPersonModel (project.ProjectID, project.AgreementType)),
                    x.IsDeleted
                )).GroupBy(x=> x.ID).Select(x => x.FirstOrDefault());
            if (peopleVsProjects.Any())
            {
                LogGet(AllPeopleProjectsEntityName);
                return new JsonResult(peopleVsProjects);
            }
            LogErrorOnGetNoData(AllPeopleProjectsEntityName);            
            return NotFound("no data available");
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<PersonEntity>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAsync()
        {
            IEnumerable<PersonEntity> people = await _peopleRepository.GetAllAsync();
            IEnumerable<PersonModel> mappedPeople = 
                        _mapper.Map<IEnumerable<PersonEntity>,IEnumerable<PersonModel>>(people);
            if (mappedPeople.Any())
            {
                LogGet(PersonEntityName);
                return new JsonResult(mappedPeople);
            }
            LogErrorOnGetNoData(PersonEntityName);            
            return NotFound("no data available");
        }

        [HttpPut(ID)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> UpdateAsync(int personID, PersonModel entity)
        {
            if(entity != null)
            {
                var person = _mapper.Map<PersonModel, PersonEntity>(entity);
                if (await _peopleRepository.UpdateAsync(personID, person))
                {
                    LogPut(personID, PersonEntityName, entity);
                    return Ok();
                }
                LogErrorOnPut(personID, PersonEntityName, entity);
                return BadRequest("error on updating");
            }
            return BadRequest("model is empty");
        }

        [HttpPut("ManagePersonProjects/{personID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> UpdateAsync(int personID, IEnumerable<PersonAndProjectModel> entities)
        {
            IEnumerable<PersonAndProjectEntity> mappedPeopleAndProjects = 
                        _mapper.Map<IEnumerable<PersonAndProjectModel>,IEnumerable<PersonAndProjectEntity>>(entities);
            if (await _peopleAndProjectsRepository.UpdateCollection(personID, mappedPeopleAndProjects))
            {
                LogPut(personID, AllPeopleProjectsEntityName, entities);
                return Ok();
            }
            LogErrorOnPut(personID, AllPeopleProjectsEntityName, entities);
            return BadRequest("error on updating");
        }
        
        [HttpDelete(ID)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> DeleteAsync(int personID)
        {
            if (await _peopleRepository.DeleteAsync(personID))
            {
                LogDelete(personID,PersonEntityName);                
                return Ok();
            }
            LogErrorOnDelete(personID, PersonEntityName);            
            return BadRequest("can't delete this entity");
        }
    }
}