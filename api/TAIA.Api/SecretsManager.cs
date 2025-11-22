using System;
using System.IO;
using System.Text;
using System.Text.Json;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;

namespace TAIA.Api
{
    public static class SecretManager
    {
        public static string GetDbConnectionString(string secretName)
        {
            var secret = JsonSerializer.Deserialize<SqlServerConnectionSecret>(Get(secretName));
            return string.Format("Server={0};Database={1};User={2};Password={3}",
                secret.host,
                secret.dbname,
                secret.username,
                secret.password);
        }

        public static string Get(string secretName)
        {
            var config = new AmazonSecretsManagerConfig();
            var client = new AmazonSecretsManagerClient(config);

            var request = new GetSecretValueRequest
            {
                SecretId = secretName
            };

            GetSecretValueResponse response = null;
            try
            {
                response = client.GetSecretValueAsync(request).Result;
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

            // Decrypts secret using the associated KMS CMK.
            // Depending on whether the secret is a string or binary, one of these fields will be populated.
            if (response.SecretString != null)
            {
                return response.SecretString;
            }
            else
            {
                using var memoryStream = response.SecretBinary;
                using StreamReader reader = new(memoryStream);
                return Encoding.UTF8.GetString(Convert.FromBase64String(reader.ReadToEnd()));
            }
        }
    }

    internal class SqlServerConnectionSecret
    {
        public string username { get; set; }
        public string password { get; set; }
        public string engine { get; set; }
        public string host { get; set; }
        public int port { get; set; }
        public string dbname { get; set; }
    }
}
