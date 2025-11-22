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
    public class CustomersController : BaseController
    {
        private const string ID = "{customerID}";

        private readonly ICustomersRepository _customersRepository;
        private readonly IMapper _mapper;
        private readonly string CustomerEntityName = "Customer";
        private readonly string CustomerInfoEntityName = "Customer Info";


        public CustomersController(ICustomersRepository customersRepository, IMapper mapper)
        {
            _customersRepository = customersRepository;
            _mapper = mapper;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> CreateAsync(CustomerModel entity)
        {
            if (entity != null)
            {
                var customer = _mapper.Map<CustomerModel, CustomerEntity>(entity);
                if (await _customersRepository.CreateAsync(customer))
                {
                    LogPost(CustomerEntityName, customer);
                    return Ok();
                }
                LogErrorOnPost(CustomerEntityName, entity);
                return BadRequest("error on creating");
            }
            return BadRequest("model is empty");
        }

        [HttpGet(ID)]
        [ProducesResponseType(typeof(CustomerModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAsync(int customerID)
        {
            CustomerEntity customer = await _customersRepository.GetAsync(customerID);
            if (customer != null)
            {
                CustomerModel mappedCustomer = _mapper.Map<CustomerEntity, CustomerModel>(customer);
                LogGetById(customerID, CustomerEntityName);
               return Ok(mappedCustomer);
            }
            LogErrorOnGetByIdNoData(customerID,CustomerEntityName);
            return NotFound("no data available");
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CustomerModel>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAsync()
        {
            IEnumerable<CustomerEntity> customers = await _customersRepository.GetAllAsync();
            IEnumerable<CustomerModel> mappedCustomers =
                _mapper.Map<IEnumerable<CustomerEntity>, IEnumerable<CustomerModel>>(customers);
            if (mappedCustomers != null && mappedCustomers.Any())
            {
                LogGet(CustomerEntityName);
                return new JsonResult(mappedCustomers);
            }
            LogErrorOnGetNoData(CustomerEntityName);
            return NotFound("no data available");
        }

        [HttpGet("GetAllData")]
        [ProducesResponseType(typeof(IEnumerable<CustomerInfo>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllDataAsync()
        {
            IEnumerable<CustomerInfo> customerRateCards = await _customersRepository.GetAllDataAsync();
            if (customerRateCards != null && customerRateCards.Any())
            {
                LogGet(CustomerInfoEntityName);
                return new JsonResult(customerRateCards);
            }
            LogErrorOnGetNoData(CustomerInfoEntityName);
            return NotFound("no data available");
        }

        [HttpPut(ID)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> UpdateAsync(int customerID, CustomerModel entity)
        {
            if (entity != null)
            {
                var customer = _mapper.Map<CustomerModel, CustomerEntity>(entity);
                if (await _customersRepository.UpdateAsync(customerID, customer))
                {
                    LogPut(customerID, CustomerEntityName, entity);
                    return Ok();
                }
                LogErrorOnPut(customerID, CustomerEntityName, entity);
                return BadRequest("error on updating");
            }
            return BadRequest("model is empty");
        }

        [HttpDelete(ID)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> DeleteAsync(int customerID)
        {
            if (await _customersRepository.DeleteAsync(customerID))
            {
                LogDelete(customerID, CustomerEntityName);                
                return Ok();
            }
            LogErrorOnDelete(customerID, CustomerEntityName);
            return BadRequest("can't delete this entity");
        }
    }
}