using System.Threading.Tasks;
using TAIA.Domain.Models.FileModels;
using TAIA.Domain.Models.InputModels;

namespace TAIA.Domain.IServices
{
    public interface IInvoiceService
    {
        Task<InvoiceFileModel> GetDataAsync(InvoiceInputPdfModel invoiceInputPdfData);
    }
}