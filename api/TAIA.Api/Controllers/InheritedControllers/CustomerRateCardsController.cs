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
    public class CustomerRateCardsController : BaseController
    {
        private const string ID = "{customerRateCardID}";

        private readonly ICustomerRateCardsRepository _crcRepository;
        private readonly IMapper _mapper;
        private readonly string CustomerRateCardEntityName = "CustomerRateCard";
        private readonly string CustomerRateCardInfoEntityName = "CustomerRateCardInfo";


        public CustomerRateCardsController(ICustomerRateCardsRepository repository, IMapper mapper)
        {
            _crcRepository = repository;
            _mapper = mapper;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> CreateAsync(CustomerRateCardModel entity)
        {
            if (entity != null)
            {
                var customer = _mapper.Map<CustomerRateCardModel, CustomerRateCardEntity>(entity);
                if (await _crcRepository.CreateAsync(customer))
                {
                    LogPost(CustomerRateCardEntityName,customer);                    
                    return Ok();
                }
                LogErrorOnPost(CustomerRateCardEntityName, customer);
                return BadRequest("error on creating");
            }
            return BadRequest("model is empty");
        }

        [HttpGet(ID)]
        [ProducesResponseType(typeof(CustomerRateCardModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAsync(int customerRateCardID)
        {
            CustomerRateCardEntity crc = await _crcRepository.GetAsync(customerRateCardID);
            if (crc != null)
            {
                CustomerRateCardModel mappedCustomerRateCard =
                    _mapper.Map<CustomerRateCardEntity, CustomerRateCardModel>(crc);
                LogGetById(customerRateCardID, CustomerRateCardEntityName);
                return Ok(mappedCustomerRateCard);
            } 
            LogErrorOnGetByIdNoData(customerRateCardID, CustomerRateCardEntityName);            
            return NotFound("no data available");
        }

        [HttpGet("GetAllData")]
        [ProducesResponseType(typeof(IEnumerable<CustomerRateCardInfo>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllDataAsync()
        {
            IEnumerable<CustomerRateCardInfo> customerRateCards = await _crcRepository.GetAllDataAsync();
            if (customerRateCards != null && customerRateCards.Any())
            {
                LogGet(CustomerRateCardInfoEntityName);
                return new JsonResult(customerRateCards);
            }
            LogErrorOnGetNoData(CustomerRateCardInfoEntityName);            
            return NotFound("no data available");
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CustomerRateCardModel>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAsync()
        {
            IEnumerable<CustomerRateCardEntity> crcs = await _crcRepository.GetAllAsync();
            IEnumerable<CustomerRateCardModel> mappedCustomerRateCards =
                _mapper.Map<IEnumerable<CustomerRateCardEntity>, IEnumerable<CustomerRateCardModel>>(crcs);
            if (mappedCustomerRateCards.Any())
            {
                LogGet(CustomerRateCardEntityName);
                return new JsonResult(mappedCustomerRateCards);
            }

            LogErrorOnGetNoData(CustomerRateCardEntityName);
            return NotFound("no data available");
        }

        [HttpPut(ID)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> UpdateAsync(int customerRateCardID, CustomerRateCardModel entity)
        {
            if (entity != null)
            {
                var mappedCustomerRateCard = _mapper.Map<CustomerRateCardModel, CustomerRateCardEntity>(entity);
                if (await _crcRepository.UpdateAsync(customerRateCardID, mappedCustomerRateCard))
                {
                    LogPut(customerRateCardID,CustomerRateCardEntityName,mappedCustomerRateCard);
                    return Ok();
                }
                LogErrorOnPut(customerRateCardID,CustomerRateCardEntityName,entity);
                return BadRequest("error on updating");
            }
            return BadRequest("model is empty");
        }

        [HttpDelete(ID)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> DeleteAsync(int customerRateCardID)
        {
            if (await _crcRepository.DeleteAsync(customerRateCardID))
            {
                LogDelete(customerRateCardID,CustomerRateCardEntityName);
                return Ok();
            }
            LogErrorOnDelete(customerRateCardID, CustomerRateCardEntityName);            
            return BadRequest("can't delete this entity");
        }
    }
}