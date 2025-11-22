using System.Linq;
using System.Threading.Tasks;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IServices;
using TAIA.Domain.IRepositories;
using TAIA.Domain.Models.FileModels;
using TAIA.Domain.Models.InputModels;

namespace TAIA.App.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _invoiceRepository;

        public InvoiceService(IInvoiceRepository invoiceRepository)
        {
            _invoiceRepository = invoiceRepository;
        }

        public async Task<InvoiceFileModel> GetDataAsync(InvoiceInputPdfModel invoiceInputPdfData)
        {
            var invoiceRatesServices = await _invoiceRepository.GetInvoiceServices(invoiceInputPdfData.CustomerId, invoiceInputPdfData.StartDate, invoiceInputPdfData.EndDate);
            if (invoiceRatesServices != null && invoiceRatesServices.Any())
            {
                var invoiceCustomerServices = await _invoiceRepository.GetInvoiceCustomersDetails(invoiceInputPdfData.CustomerId);
                if (invoiceCustomerServices != null)
                {
                    string newInvoiceName = $"{invoiceCustomerServices.CustomerName} Invoice {invoiceInputPdfData.InvoiceNumber}";
                    InvoiceEntity newInvoice = new InvoiceEntity(invoiceInputPdfData.CustomerId, newInvoiceName, invoiceInputPdfData.InvoiceDate, invoiceInputPdfData.StartDate, invoiceInputPdfData.EndDate);
                    await _invoiceRepository.AddAsync(newInvoice);
                    return new InvoiceFileModel(invoiceCustomerServices, invoiceRatesServices, invoiceInputPdfData.InvoiceDate, invoiceInputPdfData.InvoiceNumber);
                }
            }

            return null;
        }
    }
}