using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;

using Amazon.Lambda.Core;
using Amazon.Lambda.APIGatewayEvents;
using System;
using TAIA.Infrastructure.DBmigration.MySQL;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.Json.JsonSerializer))]

namespace Taia.DB
{

    public class TaiaDbFunction
    {
        public TaiaDbFunction()
        {
            SetupExceptionHandling();
        }

        public async Task<APIGatewayProxyResponse> FunctionHandler(APIGatewayProxyRequest apigProxyEvent, ILambdaContext context)
        {
            try
            {
                context.Logger.LogLine("Starting database update.");
                string secretArn = GetVariable("CONNECTION_SECRET");
                string conString = await SecretManager.GetDbConnectionString(secretArn);
                context.Logger.LogLine("Got connection secret.");

                var dbTool = new DBmigrationTool(conString);
                context.Logger.LogLine("Connecting to database.");

                bool includeTestScripts = false;
                if(apigProxyEvent !=null && apigProxyEvent.QueryStringParameters != null)
                {
                    if(apigProxyEvent.QueryStringParameters["withTestScripts"] != null)
                    {
                        includeTestScripts = Boolean.Parse(apigProxyEvent.QueryStringParameters["withTestScripts"]);
                        context.Logger.LogLine("Value of withTestScripts parameter: " + apigProxyEvent.QueryStringParameters["withTestScripts"]);
                    }
                }
                bool updateResult = dbTool.EnsureDB(includeTestScripts);
                string message = updateResult ? "Database was updated." : "No need in updates. Database has the latest version.";

                return CreateResponse(message);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
                return CreateResponse($"An error has occured during database update: {ex.Message}");
            }
        }

        private string GetVariable(string name)
        {
            return Environment.GetEnvironmentVariable(name);
        }
        
        private APIGatewayProxyResponse CreateResponse(string message)
        {
            var body = new Dictionary<string, string>
            {
                { "message", message }
            };

            return new APIGatewayProxyResponse
            {
                Body = JsonConvert.SerializeObject(body),
                StatusCode = 200,
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
            };
        }

        private void SetupExceptionHandling()
        {
            TaskScheduler.UnobservedTaskException += (object sender, UnobservedTaskExceptionEventArgs eventArgs) =>
            {
                eventArgs.SetObserved();
                eventArgs.Exception.Handle(ex =>
                {
                    Console.WriteLine("Exception type: {0}", ex.GetType());
                    return true;
                });
            };
        }
    }
}
