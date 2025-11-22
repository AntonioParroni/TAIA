using Dapper;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IRepositories;

namespace TAIA.Infrastructure.Data.MySQL.BaseRepositories
{
    public class PositionsRepository<TEntity> : IBaseRepository<TEntity> where TEntity : PositionEntity
    {
        private readonly string connectionString;

        public PositionsRepository(string conn)
        {
            connectionString = conn;
        }

        public async Task<bool> CreateAsync(TEntity entity)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = "INSERT INTO Positions (PositionName) VALUES(@PositionName)";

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
                    @" UPDATE Positions
                       LEFT JOIN CustomerRateCards ON CustomerRateCards.PositionID = Positions.ID
                       SET Positions.IsDeleted = true,
                           CustomerRateCards.IsDeleted = true
                       WHERE Positions.ID = @id
                    ", new { id }) > 0;
            }
        }

        public async Task<TEntity> GetAsync(int id)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryFirstOrDefaultAsync<TEntity>(
                    @"  SELECT * 
                        FROM Positions
                        WHERE ID = @id
                        AND Positions.IsDeleted = false
                    ", new { id });
            }
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryAsync<TEntity>("SELECT * FROM Positions WHERE Positions.IsDeleted = false");
            }
        }

        public async Task<bool> UpdateAsync(int id, TEntity entity)
        {
            entity.ID = id;
            
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = 
                    @" UPDATE Positions 
                       SET PositionName = @PositionName
                       WHERE ID = @ID
                       AND Positions.IsDeleted = false
                    ";

                bool result = false;
                result = await db.ExecuteAsync(sqlQuery, entity) > 0;
                return result;
            }
        }
    }
}
