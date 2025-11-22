using DbUp;
using System;
using System.Reflection;

namespace TAIA.Infrastructure.DBmigration.MySQL
{
    public class DBmigrationTool
    {
        private readonly string connectionString;

        public DBmigrationTool(string conn)
        {
            connectionString = conn;
        }
        
        public bool EnsureDB(bool withTestScripts = false)
        {            
            EnsureDatabase.For.MySqlDatabase(connectionString);

            var upgradeEngine = DeployChanges
                .To
                .MySqlDatabase(connectionString)
                .WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly(), script => {
                    if (!withTestScripts)
                    {
                        if (script.StartsWith("TAIA.Infrastructure.DBmigration.MySQL.Schema_scripts"))
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        return true;
                    }
                })
                .WithTransaction()
                .LogToConsole()
                .Build();

            if (upgradeEngine.IsUpgradeRequired())
            {
                return upgradeEngine.PerformUpgrade().Successful;
            }

            return true;
        }
    }
}
