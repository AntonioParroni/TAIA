using Dapper;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IRepositories;
using TAIA.Domain.Models;
using TAIA.Domain.Models.InfoModels;

namespace TAIA.Infrastructure.Data.MySQL.BaseRepositories
{
    public class CustomerRateCardsRepository : ICustomerRateCardsRepository
    {
        private readonly string connectionString;

        public CustomerRateCardsRepository(string conn)
        {
            connectionString = conn;
        }

        public async Task<bool> CreateAsync(CustomerRateCardEntity entity)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = "INSERT INTO CustomerRateCards (ProjectID, PositionID, Rate, SignoffDate)" +
                    "VALUES(@ProjectID, @PositionID, @Rate, @SignoffDate)";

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
                    @" Update CustomerRateCards
                       SET IsDeleted = true
                       WHERE ID = @id
                    ", new { id }) > 0;
            }
        }

        public async Task<CustomerRateCardEntity> GetAsync(int id)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryFirstOrDefaultAsync<CustomerRateCardEntity>(
                    @" SELECT *
                       FROM CustomerRateCards
                       WHERE ID = @id
                       AND IsDeleted = false
                    ", new { id });
            }
        }

        public async Task<IEnumerable<CustomerRateCardEntity>> GetAllAsync()
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryAsync<CustomerRateCardEntity>(
                    @"SELECT *
                      FROM CustomerRateCards
                      WHERE IsDeleted = false
                    ");
            }
        }

        public async Task<bool> UpdateAsync(int id, CustomerRateCardEntity entity)
        {
            // I don't get how to use this "id" parameter here otherwise.
            // Maybe if entity.ID somehow != "id" we have to check it here and set to it "id"?
            // Assuming that "id" parameter is 100% correct and entity.ID maybe not.
            entity.ID = id;

            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = 
                    @" UPDATE CustomerRateCards 
                       SET ProjectID = @ProjectID,
                           PositionID = @PositionID, 
                           Rate = @Rate,
                           SignoffDate = @SignoffDate 
                       WHERE ID = @ID
                       AND IsDeleted = false";

                bool result = false;
                result = await db.ExecuteAsync(sqlQuery, entity) > 0;
                return result;
            }
        }

        public async Task<IEnumerable<CustomerRateCardInfo>> GetAllDataAsync()
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryAsync<CustomerRateCardInfo>(
                    @"SELECT CustomerRateCards.ID, Projects.ID as ProjectID, Customers.CustomerName, Projects.AgreementType, Positions.ID as PositionID, Positions.PositionName,
                             CustomerRateCards.Rate, CustomerRateCards.SignoffDate, Customers.Currency, CustomerRateCards.IsDeleted
                      FROM CustomerRateCards 
                      JOIN Positions ON Positions.ID = CustomerRateCards.PositionID
                      JOIN Projects ON Projects.ID = CustomerRateCards.ProjectID
                      JOIN Customers ON Projects.CustomerID = Customers.ID 
                      WHERE CustomerRateCards.IsDeleted = false 
                      AND Positions.IsDeleted = false
                      AND Projects.IsDeleted = false
                      AND Customers.IsDeleted = false
                    ");
            }
        }
    }
}
