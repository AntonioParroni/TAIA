using Dapper;
using Dapper.Contrib.Extensions;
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
    public class PeopleRepository : IPeopleRepository
    {
        private readonly string connectionString;

        public PeopleRepository(string conn)
        {
            connectionString = conn;
        }

        public async Task<bool> CreateAsync(PersonEntity person)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = "INSERT INTO People (PersonName, PositionID) " +
                    "VALUES(@PersonName, @PositionID)";

                bool result = false;
                result = await db.ExecuteAsync(sqlQuery, person) > 0;
                return result;
            }
        }

        public async Task<int> CreateAndGetIdAsync(PersonEntity person)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = @"INSERT INTO People (PersonName, PositionID) 
                                    VALUES(@PersonName, @PositionID);
                                    SELECT last_insert_id();";
                var resultId = await db.QuerySingleAsync<int>(sqlQuery, person) ;
                return resultId;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.ExecuteAsync(
                    @" UPDATE People
                       LEFT JOIN PeopleAndProjects ON People.ID = PeopleAndProjects.PersonID
                       SET People.IsDeleted = true,
                           PeopleAndProjects.IsDeleted = true
                       WHERE People.ID = @id
                    ", new { id }) > 0;
            }
        }

        public async Task<PersonEntity> GetAsync(int id)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryFirstOrDefaultAsync<PersonEntity>(
                    @" SELECT *
                       FROM People
                       WHERE ID = @id
                       AND People.IsDeleted = false
                    ", new { id });
            }
        }

        public async Task<IEnumerable<PersonEntity>> GetAllAsync()
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryAsync<PersonEntity>(
                    @" SELECT *
                       FROM People
                       WHERE People.IsDeleted = false
                    ");
            }
        }

        public async Task<bool> UpdateAsync(int id, PersonEntity person)
        {
            person.ID = id;
            
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = 
                    @" UPDATE People 
                       SET PersonName = @PersonName, 
                           PositionID = @PositionID 
                       WHERE ID = @ID
                       AND People.IsDeleted = false
                    ";

                bool result = false;
                result = await db.ExecuteAsync(sqlQuery, person) > 0;
                return result;
            }
        }

        public async Task<PersonEntity> GetByPersonNameAsync(string personName)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryFirstAsync<PersonEntity>(
                @" SELECT *
                   FROM People
                   WHERE PersonName = @personName
                   AND People.IsDeleted = false
                ",
                new { personName });
            }
        }

        public async Task<IEnumerable<PersonInfo>> GetAllDataAsync()
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryAsync<PersonInfo>(
                    @"SELECT People.Id, People.PersonName, People.PositionId, Positions.PositionName,
                             PeopleAndProjects.ProjectID, Projects.AgreementType, People.IsDeleted
                      FROM People 
                      JOIN Positions ON Positions.ID = People.PositionId AND Positions.IsDeleted = false
                      LEFT JOIN PeopleAndProjects ON PeopleAndProjects.PersonID = People.ID AND PeopleAndProjects.IsDeleted = false
                      LEFT JOIN Projects ON Projects.ID = PeopleAndProjects.ProjectID
                      WHERE People.IsDeleted = false 
                    ");
            }
        }

    }
}
