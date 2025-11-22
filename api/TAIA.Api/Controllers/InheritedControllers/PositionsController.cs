using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TAIA.Api.Models;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IRepositories;

namespace TAIA.Api.Controllers.InheritedControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PositionsController : BaseController
    {
        private const string ID = "{positionID}";
        private readonly string PositionEntityName = "Position";
        private readonly IBaseRepository<PositionEntity> _positionsRepository;
        private readonly IMapper _mapper;


        public PositionsController(IBaseRepository<PositionEntity> repository, IMapper mapper)
        {
            _positionsRepository = repository;
            _mapper = mapper;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> CreateAsync(PositionModel entity)
        {
            if (entity != null)
            {
                var position = _mapper.Map<PositionModel, PositionEntity>(entity);
                if (await _positionsRepository.CreateAsync(position))
                {
                    LogPost(PositionEntityName, entity);
                    return Ok();
                }

                LogErrorOnPost(PositionEntityName, entity);
                return BadRequest("error on creating");
            }

            return BadRequest("model is empty");
        }

        [HttpGet(ID)]
        [ProducesResponseType(typeof(PositionModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAsync(int positionID)
        {
            PositionEntity position = await _positionsRepository.GetAsync(positionID);
            if (position != null)
            {
                PositionModel mappedPosition = _mapper.Map<PositionEntity, PositionModel>(position);
                LogGetById(positionID, PositionEntityName);
                return Ok(mappedPosition);
            }

            LogErrorOnGetByIdNoData(positionID, PositionEntityName);
            return NotFound("no data available");
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<PositionModel>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAsync()
        {
            IEnumerable<PositionEntity> positions = await _positionsRepository.GetAllAsync();
            IEnumerable<PositionModel> mappedPositions =
                _mapper.Map<IEnumerable<PositionEntity>, IEnumerable<PositionModel>>(positions);
            if (positions.Any())
            {
                LogGet(PositionEntityName);
                return new JsonResult(mappedPositions);
            }

            LogErrorOnGetNoData(PositionEntityName);
            return NotFound("no data available");
        }

        [HttpPut(ID)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> UpdateAsync(int positionID, PositionModel entity)
        {
            if (entity != null)
            {
                var position = _mapper.Map<PositionModel, PositionEntity>(entity);
                if (await _positionsRepository.UpdateAsync(positionID, position))
                {
                    LogPut(positionID, PositionEntityName, entity);
                    return Ok();
                }

                LogErrorOnPut(positionID, PositionEntityName, entity);
                return BadRequest("error on updating");
            }

            return BadRequest("model is empty");
        }

        [HttpDelete(ID)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> DeleteAsync(int positionID)
        {
            if (await _positionsRepository.DeleteAsync(positionID))
            {
                LogDelete(positionID,PositionEntityName);
                return Ok();
            }

            LogErrorOnDelete(positionID, PositionEntityName);
            return BadRequest("can't delete this entity");
        }
    }
}