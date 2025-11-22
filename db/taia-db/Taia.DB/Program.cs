using System;
using System.IO;
using Microsoft.Extensions.Configuration;
using TAIA.Infrastructure.DBmigration.MySQL;

namespace Taia.DB
{
    public class Program
    {
        static void Main(string[] args)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false);

            IConfiguration config = builder.Build();
            string conString = config.GetConnectionString("TaiaDB");
            var dbTool = new DBmigrationTool(conString);
            Console.WriteLine("Connecting to database.");
            bool updateResult = dbTool.EnsureDB();

            string message = updateResult ? "Database was updated." : "No need to updated. Database has the latest version.";
            Console.WriteLine(message);
        }
    }
}
