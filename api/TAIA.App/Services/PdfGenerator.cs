using System.Threading.Tasks;
using System.Text.Json;
using System.Text;
using Microsoft.Extensions.Configuration;
using TAIA.Domain.IServices;
using TAIA.Domain.Models.Outputs;
using System.Net.Http;
using TAIA.Domain.Models.FileModels;
using Microsoft.Extensions.Logging;

namespace TAIA.App.Services
{
    public class PdfGenerator : IPdfGenerator
    {
        private readonly string url;
        private readonly ILogger<PdfGenerator> _logger;


        public PdfGenerator(IConfiguration configuration, ILogger<PdfGenerator> logger)
        {
            url = configuration.GetSection("PdfServiceUrl").Value + "GetPDF";
            _logger = logger;
        }

        public async Task<OperationResult<PdfResult>> GeneratePdfAsync<TModel>(
            TModel pdfModel) where TModel : PdfFileModel
        {
            _logger.LogInformation($"Call PDF Service: {url}");
            HttpClient client = new HttpClient();
            var content = new StringContent(JsonSerializer.Serialize(pdfModel), Encoding.UTF8, "application/json");
            
            var result = await client.PostAsync(url, content);
            result.EnsureSuccessStatusCode();
           
            _logger.LogInformation($"PDF Service successfully created file.");
            return OperationResult<PdfResult>.Ok("File successfully created",
                new PdfResult(pdfModel?.FileName, await result.Content.ReadAsByteArrayAsync()));
        }
    }
}