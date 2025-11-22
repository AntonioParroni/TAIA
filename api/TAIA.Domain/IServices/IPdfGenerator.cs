using System.Threading.Tasks;
using TAIA.Domain.Models.FileModels;
using TAIA.Domain.Models.Outputs;

namespace TAIA.Domain.IServices
{
    public interface IPdfGenerator 
    {
        Task<OperationResult<PdfResult>> GeneratePdfAsync<TModel>(TModel pdfModel) where TModel : PdfFileModel;
    }
}
