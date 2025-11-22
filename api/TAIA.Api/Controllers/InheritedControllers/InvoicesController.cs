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
using TAIA.Domain.Models.FileModels;
using TAIA.Domain.Models.InfoModels;
using TAIA.Domain.Models.InputModels;

namespace TAIA.Api.Controllers.InheritedControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController : BaseController
    {
        private const string ID = "{invoiceID}";

        private readonly IInvoiceRepository _invoicesRepository;
        private readonly IPdfGenerator _pdfGenerator;
        private readonly IInvoiceService _invoiceService;
        private readonly string InvoiceEntityName = "Invoice";
        private readonly string InvoiceInfoEntityName = "Invoice Info";
        private readonly string InvoiceCustomerCounterEntityName = "Invoice Customer Counter";


        public InvoicesController(IInvoiceRepository repository, IPdfGenerator pdfGenerator,
            IInvoiceService invoiceService)
        {
            _invoicesRepository = repository;
            _pdfGenerator = pdfGenerator;
            _invoiceService = invoiceService;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> CreateAsync(InvoiceEntity entity)
        {
            if (await _invoicesRepository.CreateAsync(entity))
            {
                LogPost(InvoiceEntityName, entity);
                return Ok();
            }
            LogErrorOnPost(InvoiceEntityName, entity);
            return BadRequest("error on creating");
        }

        [HttpGet(ID)]
        [ProducesResponseType(typeof(InvoiceEntity), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAsync(int invoiceID)
        {
            InvoiceEntity invoice = await _invoicesRepository.GetAsync(invoiceID);
            if (invoice != null)
            {
                LogGetById(invoiceID, InvoiceEntityName);
                return Ok(invoice);
            }
            LogErrorOnGetByIdNoData(invoiceID, InvoiceEntityName);
            return NotFound("no data available");
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<InvoiceEntity>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAsync()
        {
            IEnumerable<InvoiceEntity> invoices = await _invoicesRepository.GetAllAsync();
            if (invoices.Any())
            {
                LogGet(InvoiceEntityName);
                return new JsonResult(invoices);
            }
            LogErrorOnGetNoData(InvoiceEntityName);
            return NotFound("no data available");
        }

        [HttpGet("GetInvoiceInfoData")]
        [ProducesResponseType(typeof(IEnumerable<InvoiceInfo>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetInvoiceInfoData()
        {
            IEnumerable<InvoiceInfo> invoicesInfo = await _invoicesRepository.GetInvoiceInfoData();
            if (invoicesInfo.Any())
            {
                LogGet(InvoiceInfoEntityName);
                return new JsonResult(invoicesInfo);
            }
            LogErrorOnGetNoData(InvoiceInfoEntityName);
            return NotFound("no data available");
        }

        [HttpGet("GetInvoiceCustomerCountData")]
        [ProducesResponseType(typeof(IEnumerable<InvoiceCustomerCounter>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetInvoiceCustomerCountData()
        {
            IEnumerable<InvoiceCustomerCounter> invoicesCustomerCounters =
                await _invoicesRepository.GetInvoiceCustomerCounterData();
            if (invoicesCustomerCounters.Any())
            {
                LogGet(InvoiceCustomerCounterEntityName);
                return new JsonResult(invoicesCustomerCounters);
            }
            LogErrorOnGetNoData(InvoiceCustomerCounterEntityName);
            return NotFound("no data available");
        }

        [HttpGet("GetPdf")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> GetPdf([FromQuery] InvoiceInputPdfModel invoiceInputPdfData)
        {
            Logger.LogInformation($"Generating an Invoice. Request: {JsonSerializer.Serialize(invoiceInputPdfData)}");
            var reportData = await _invoiceService.GetDataAsync(invoiceInputPdfData);
            Logger.LogInformation(
                $"Invoice data retrieved. An Invoice was successfully created and saved to database. Customer: {invoiceInputPdfData.CustomerId}");

            if (reportData != null)
            {
                var pdfResult = await _pdfGenerator.GeneratePdfAsync<InvoiceFileModel>(reportData);
                if (pdfResult.IsOperationOK)
                {
                    Logger.LogInformation(
                        $"An Invoice was successfully created. Customer: {invoiceInputPdfData.CustomerId}");
                    return SendPdf(pdfResult);
                }
                Logger.LogError("Error Generating Invoice");
                return BadRequest(pdfResult.ResultMessage);
            }

            Logger.LogWarning("There is no data for selected period. Customer: {customer}",
                invoiceInputPdfData.CustomerId);
            return BadRequest("Data for invoice for selected customer isn`t available");
        }

        [HttpPut(ID)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> UpdateAsync(int invoiceID, InvoiceEntity entity)
        {
            if (await _invoicesRepository.UpdateAsync(invoiceID, entity))
            {
               LogPut(invoiceID, InvoiceEntityName, entity);
               return Ok();
            }
            LogErrorOnPut(invoiceID, InvoiceEntityName, entity);
            return BadRequest("error on updating");
        }

        [HttpDelete(ID)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> DeleteAsync(int invoiceID)
        {
            if (await _invoicesRepository.DeleteAsync(invoiceID))
            {
                LogDelete(invoiceID,InvoiceEntityName);
                return Ok();
            }
            LogErrorOnDelete(invoiceID, InvoiceEntityName);
            return BadRequest("can't delete this entity");
        }
    }
}