using Dapper;
using Dapper.Contrib.Extensions;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IRepositories;
using TAIA.Domain.Models;

namespace TAIA.Infrastructure.Data.MySQL.BaseRepositories
{
    public class PeopleAndProjectsRepository : IPeopleAndProjectsRepository
    {
        private readonly string connectionString;

        public PeopleAndProjectsRepository(string conn)
        {
            connectionString = conn;
        }

        public async Task<bool> CreateAsync(PersonAndProjectEntity entity)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = 
                    @" INSERT INTO PeopleAndProjects (PersonID, ProjectID) 
                       VALUES(@PersonID, @ProjectID)";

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
                    @" UPDATE PeopleAndProjects
                       SET IsDeleted = true
                       WHERE ID = @id
                    ", new { id }) > 0;
            }
        }

        public async Task<PersonAndProjectEntity> GetAsync(int id)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryFirstOrDefaultAsync<PersonAndProjectEntity>(
                    @" SELECT *
                       FROM PeopleAndProjects
                       WHERE ID = @id
                       AND IsDeleted = false
                    ", new { id });
            }
        }

        public async Task<IEnumerable<PersonAndProjectEntity>> GetAllAsync()
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryAsync<PersonAndProjectEntity>(
                    @" SELECT *
                       FROM PeopleAndProjects
                       WHERE IsDeleted = false
                    ");
            }
        }

        public async Task<bool> UpdateAsync(int id, PersonAndProjectEntity entity)
        {
            entity.ID = id;

            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                var sqlQuery = 
                    @" UPDATE PeopleAndProjects 
                       SET PersonID = @PersonID,
                           ProjectID = @ProjectID 
                       WHERE ID = @ID
                       AND IsDeleted = false
                    ";

                bool result = false;
                result = await db.ExecuteAsync(sqlQuery, entity) > 0;
                return result;
            }
        }

        public async Task<bool> UpdateCollection(int personID ,IEnumerable<PersonAndProjectEntity> collection)
        {
            var result = false;
            using (IDbConnection db = new MySqlConnection(connectionString))
            {  
                db.Open();
                using (var transaction = db.BeginTransaction())
	            {
                    await db.ExecuteAsync(
                        @"UPDATE PeopleAndProjects
                        SET IsDeleted = true
                        WHERE PersonID = @PersonID
                        ", 
                    new {PersonID = personID}, transaction: transaction);
                    
                    var identity = await db.InsertAsync(collection);

                    if(identity == collection.Count()){
                        result = true;
                        transaction.Commit();
                    }
                }
                db.Close();

                return result;
                
            }
        }

    }
}
