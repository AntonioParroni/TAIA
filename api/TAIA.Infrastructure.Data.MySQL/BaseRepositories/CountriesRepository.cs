using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using MySql.Data.MySqlClient;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IRepositories;

namespace TAIA.Infrastructure.Data.MySQL.BaseRepositories
{
    public class CountriesRepository<TEntity> : IBaseRepository<TEntity> where TEntity : CountryEntity
    {
        private readonly string connectionString;

        public CountriesRepository(string conn)
        {
            connectionString = conn;
        }
        public async Task<bool> CreateAsync(TEntity entity)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = "INSERT INTO Countries (Country, LocaleName)" +
                    "VALUES(@Country, @LocaleName)";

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
                    @" UPDATE Countries
                       SET Countries.IsDeleted = true
                       WHERE Countries.ID = @id
                    ", new { id }) > 0;
            }
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        { 
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryAsync<TEntity>("SELECT * FROM Countries WHERE IsDeleted = false");
            }
        }

        public async Task<TEntity> GetAsync(int id)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryFirstOrDefaultAsync<TEntity>(
                    @" SELECT *
                       FROM Countries
                       WHERE ID = @id
                       AND IsDeleted = false
                    ", new { id });
            }
        }

        public async Task<bool> UpdateAsync(int id, TEntity entity)
        {
            entity.ID = id;

            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = 
                    @" UPDATE Countries 
                       SET Country = @Country,
                           LocaleName = @LocaleName
                       WHERE ID = @ID
                       AND IsDeleted = false";

                bool result = false;

                result = await db.ExecuteAsync(sqlQuery, entity) > 0;

                return result;
            }
        }
    }
}