using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using MySql.Data.MySqlClient;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IRepositories;

namespace TAIA.Infrastructure.Data.MySQL.BaseRepositories
{
    public class AppUsersRepository : IAppUsersRepository
    {
        private readonly string connectionString;

        public AppUsersRepository(string conn)
        {
            connectionString = conn;
        }

        public async Task<bool> CreateAsync(AppUserEntity user)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = "INSERT INTO AppUsers (Login, Name) " + "VALUES(@Login, @Name)";

                return await db.ExecuteAsync(sqlQuery, user) > 0;
            }
        }

        public async Task<bool> DeleteAsync(string login)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.ExecuteAsync("DELETE FROM AppUsers WHERE Login = @login", new { login }) > 0;
            }
        }

        public async Task<AppUserEntity> GetAsync(string login)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryFirstOrDefaultAsync<AppUserEntity>("SELECT * FROM AppUsers WHERE Login = @login",
                    new { login });
            }
        }

        public async Task<IEnumerable<AppUserEntity>> GetAllAsync()
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryAsync<AppUserEntity>("SELECT * FROM AppUsers");
            }
        }

        public async Task<bool> UpdateAsync(string login, AppUserEntity user)
        {
            user.Login = login;

            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = "UPDATE AppUsers SET " + "Name = @Name " + "WHERE Login = @Login";

                return await db.ExecuteAsync(sqlQuery, user) > 0;
            }
        }

        public async Task<bool> CheckUserAsync(string login)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                if (await db.ExecuteScalarAsync("SELECT * FROM AppUsers WHERE Login = @login", new { login }) is string
                    result && result == login)
                    return true;
                return false;
            }
        }
    }
}