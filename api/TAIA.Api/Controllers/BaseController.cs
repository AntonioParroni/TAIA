using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TAIA.Domain.Models.Outputs;

namespace TAIA.Api.Controllers
{
    public class BaseController : ControllerBase
    {
        private readonly Lazy<ILogger> _logger;
        protected ILogger Logger => _logger.Value;
        private readonly Lazy<string> _userEmail;
        protected string UserEmail => _userEmail.Value;

        public BaseController()
        {
            _logger = new Lazy<ILogger>(() =>
                HttpContext?.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger(this.GetType()));
            _userEmail = new Lazy<string>(() =>
                HttpContext?.User.Claims.FirstOrDefault(c =>
                        c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress")
                    ?.Value);
        }

        protected FileContentResult SendPdf(OperationResult<PdfResult> generatedResult)
        {
            HttpContext.Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
            HttpContext.Response.Headers.Add("Content-Disposition", $"attachment; filename={generatedResult.ProcessingOutput.FileName}");
            HttpContext.Response.Headers.Add("Content-Length", generatedResult.ProcessingOutput.FileContent.Length.ToString());
            
            return File(generatedResult.ProcessingOutput.FileContent, "application/pdf");
        }

        protected void LogHealty()
        {
            Logger.LogInformation("Success | Healthy OK | User: {UserEmail}", UserEmail);
        }

        protected void LogGet(string entityName)
        {
            Logger.LogInformation("Success | Get {entityName} | User: {UserEmail}",entityName, UserEmail);
        }

        protected void LogGetById(int id, string entityName)
        {
            Logger.LogInformation("Success | Get {entityName} By ID {id} | User: {UserEmail}", entityName, id, UserEmail);
        }

        protected void LogDelete(int id, string entityName)
        {
            Logger.LogInformation("Success | Delete {entityName} By ID {id} | User: {UserEmail}", entityName, id, UserEmail);
        }

        protected void LogPut(int id, string entityName, object value)
        {
            Logger.LogInformation(
                "Success | Put {entityName} By ID {id} | New Data: " + JsonSerializer.Serialize(value) + "| User: {UserEmail}",
                entityName, id, value, UserEmail);
        }

        protected void LogPost(string entityName, object value)
        {
            Logger.LogInformation(
                "Success | Post {entityName} | New Data: " + JsonSerializer.Serialize(value) + "| User: {UserEmail}", entityName,
                UserEmail);
        }

        protected void LogErrorOnGetNoData(string entityName)
        {
            Logger.LogWarning("Error | Get {entityName} | No Data Available | User: {UserEmail}", entityName, UserEmail);
        }

        protected void LogErrorOnGetByIdNoData(int id, string entityName)
        {
            Logger.LogWarning("Error | Get {entityName} By ID | No Data Available By ID: {id} | User: {UserEmail}", entityName, id, UserEmail);
        }

        protected void LogErrorOnPost(string entityName, object value)
        {
            Logger.LogError("Error | Post {entityName} | On Creating Data: " + JsonSerializer.Serialize(value) + "| User: {UserEmail}",
                entityName,UserEmail);
        }

        protected void LogErrorOnPut(int id, string entityName, object value)
        {
            Logger.LogError(
                "Error | Put {entityName} | By ID: {id} | Data: " + JsonSerializer.Serialize(value) + "| User: {UserEmail}", entityName, id,
                UserEmail);
        }

        protected void LogErrorOnDelete(int id, string entityName)
        {
            Logger.LogError("Error | Delete {entityName} | By ID: {id} | User: {UserEmail}", entityName, id, UserEmail);
        }
    }
}