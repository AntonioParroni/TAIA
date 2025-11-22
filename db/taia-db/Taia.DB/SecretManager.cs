using Amazon;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Taia.DB
{
    public class SecretManager
    {
        public static async Task<string> GetDbConnectionString(string secretName)
        {
            var secret = JsonConvert.DeserializeObject<SqlServerConnectionSecret>(await Get(secretName));
            return string.Format("Server={0};Database={1};User={2};Password={3}",
                secret.host,
                secret.dbname,
                secret.username,
                secret.password);
        }

        public async Task<T> GetObject<T>(string secretName)
        {
            return JsonConvert.DeserializeObject<T>(await Get(secretName));
        }


        private static async Task<string> Get(string secretName)
        {
            var config = new AmazonSecretsManagerConfig { RegionEndpoint = RegionEndpoint.EUCentral1, Timeout = TimeSpan.FromSeconds(20) };
            var client = new AmazonSecretsManagerClient(config);

            var request = new GetSecretValueRequest
            {
                SecretId = secretName
            };

            GetSecretValueResponse response = null;
            try
            {
                response = await client.GetSecretValueAsync(request);
            }
            catch (ResourceNotFoundException)
            {
                Console.WriteLine("The requested secret " + secretName + " was not found");
            }
            catch (InvalidRequestException e)
            {
                Console.WriteLine("The request was invalid due to: " + e.Message);
            }
            catch (InvalidParameterException e)
            {
                Console.WriteLine("The request had invalid params: " + e.Message);
            }
            catch(Exception ex)
            {
                Console.WriteLine("The secret request has an exception: " + ex.Message);
            }

            // Decrypts secret using the associated KMS CMK.
            // Depending on whether the secret is a string or binary, one of these fields will be populated.
            if (response.SecretString != null)
            {
                return response.SecretString;
            }
            else
            {
                using (var memoryStream = response.SecretBinary)
                {
                    using (StreamReader reader = new StreamReader(memoryStream))
                    {
                        return Encoding.UTF8.GetString(Convert.FromBase64String(reader.ReadToEnd()));
                    }
                }
            }
        }        
    }

    internal class SqlServerConnectionSecret
    {
        public string username { get; set; }
        public string password { get; set; }
        public string engine { get; set; }
        public string host { get; set; }
        public string port { get; set; }
        public string dbname { get; set; }
    }
}
