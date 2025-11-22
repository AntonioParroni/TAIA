using Dapper;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IRepositories;
using TAIA.Domain.Models.InfoModels;

namespace TAIA.Infrastructure.Data.MySQL.BaseRepositories
{
    public class CustomersRepository : ICustomersRepository
    {
        private readonly string connectionString;

        public CustomersRepository(string conn)
        {
            connectionString = conn;
        }

        public async Task<bool> CreateAsync(CustomerEntity entity)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = "INSERT INTO Customers (CustomerName, Address, Phone, BankName, BankAddress1, BankAddress2, SWIFT, Currency, CountryID) " +
                    "VALUES(@CustomerName, @Address, @Phone, @BankName, @BankAddress1, @BankAddress2, @SWIFT, @Currency, @CountryID)";

                bool result = false;
                result = await db.ExecuteAsync(sqlQuery, entity) > 0;
                return result;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {

            using (IDbConnection db = new MySqlConnection(connectionString))
            {

                return await db.ExecuteAsync(
                    @" UPDATE Customers
                       LEFT JOIN Projects ON Projects.CustomerID = Customers.ID
                       LEFT JOIN CustomerRateCards ON CustomerRateCards.ProjectID = Projects.ID
                       LEFT JOIN PeopleAndProjects ON PeopleAndProjects.ProjectID = Projects.ID
                       LEFT JOIN Timesheets ON Timesheets.CustomerID = Customers.ID
                       LEFT JOIN Invoices ON Invoices.CustomerID = Customers.ID
                       SET Customers.IsDeleted = true,
	                       Projects.IsDeleted = true,
                           CustomerRateCards.IsDeleted = true,
                           PeopleAndProjects.IsDeleted = true,
                           Timesheets.IsDeleted = true,
                           Invoices.IsDeleted = true
                       WHERE Customers.ID = @id
                    ", new { id }) > 0;
                    
            }
        }

        public async Task<CustomerEntity> GetAsync(int id)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryFirstOrDefaultAsync<CustomerEntity>(
                    @"SELECT * 
                      FROM Customers 
                      WHERE ID = @id 
                      AND IsDeleted = false
                    ", new { id });
            }
        }

        public async Task<IEnumerable<CustomerEntity>> GetAllAsync()
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryAsync<CustomerEntity>("SELECT * FROM Customers WHERE IsDeleted = false");
            }
        }

        public async Task<IEnumerable<CustomerInfo>> GetAllDataAsync()
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                    return await db.QueryAsync<CustomerInfo>(
                    @"SELECT Customers.ID, Customers.CustomerName, Customers.Address, Customers.Phone, Customers.BankName,
                             Customers.BankAddress1, Customers.BankAddress2, Customers.SWIFT, Customers.Currency, 
                             Customers.CountryID, Countries.Country, Countries.LocaleName, Customers.IsDeleted
                      FROM Customers
                      JOIN Countries ON Customers.CountryID = Countries.ID
                      WHERE Customers.IsDeleted = false
                    ");
            }
        }

        public async Task<bool> UpdateAsync(int id, CustomerEntity entity)
        {
            entity.ID = id;

            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = 
                     @" UPDATE Customers 
                        SET CustomerName = @CustomerName, 
                            Address = @Address, 
                            Phone = @Phone, 
                            BankName = @BankName, 
                            BankAddress1 = @BankAddress1, 
                            BankAddress2 = @BankAddress2, 
                            SWIFT = @SWIFT,
                            Currency = @Currency,
                            CountryID = @CountryID
                        WHERE ID = @ID 
                        AND IsDeleted = false";

                bool result;
                result = await db.ExecuteAsync(sqlQuery, entity) > 0;
                return result;
            }
        }

    }
}
