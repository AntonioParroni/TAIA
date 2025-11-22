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
    public class ProjectsRepository : IProjectsRepository
    {
        private readonly string connectionString;

        public ProjectsRepository(string conn)
        {
            connectionString = conn;
        }

        public async Task<bool> CreateAsync(ProjectEntity project)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
               string sqlQuery = 
                    @" INSERT INTO Projects (CustomerID, AgreementType, AgreementDate, PaidInDays, RequiresInvoices, RequiresTimesheets)
                       VALUES(@CustomerID, @AgreementType, @AgreementDate, @PaidInDays, @RequiresInvoices, @RequiresTimesheets)
                    ";

                bool result;
                result = await db.ExecuteAsync(sqlQuery, project) > 0;
                return result;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.ExecuteAsync(
                    @" UPDATE Projects
                       LEFT JOIN CustomerRateCards ON Projects.ID = CustomerRateCards.ProjectID
                       LEFT JOIN PeopleAndProjects ON Projects.ID = PeopleAndProjects.ProjectID
                       SET Projects.IsDeleted = true,
                           CustomerRateCards.IsDeleted = true,
                           PeopleAndProjects.IsDeleted = true
                       WHERE Projects.ID = @id
                    ", new { id }) > 0;
            }
        }

        public async Task<ProjectEntity> GetAsync(int id)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryFirstOrDefaultAsync<ProjectEntity>(
                    @" SELECT *
                       FROM Projects
                       WHERE ID = @id
                       AND Projects.IsDeleted = false
                    ", new { id });
            }
        }
        
        public async Task<IEnumerable<ProjectInfo>> GetAllDataAsync()
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryAsync<ProjectInfo>(
                    @"SELECT P.ID, P.CustomerID, C.CustomerName, P.AgreementType, P.AgreementDate, P.PaidInDays, P.RequiresInvoices, P.RequiresTimesheets, P.IsDeleted FROM Projects P
                            JOIN Customers C on C.ID = P.CustomerID
                            WHERE C.IsDeleted = false AND P.IsDeleted = false
                            ORDER BY P.ID;");
            }
        }
        
        public async Task<IEnumerable<ProjectEntity>> GetAllAsync()
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryAsync<ProjectEntity>(
                    @" SELECT *
                       FROM Projects
                       WHERE Projects.IsDeleted = false
                    ");
            }
        }

        public async Task<bool> UpdateAsync(int id, ProjectEntity project)
        {
            project.ID = id;
            
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = 
                    @" UPDATE Projects P SET
                       P.CustomerID = @CustomerID, 
                       P.AgreementType = @AgreementType,
                       P.AgreementDate = @AgreementDate, 
                       P.PaidInDays = @PaidInDays, 
                       P.RequiresInvoices = @RequiresInvoices, 
                       P.RequiresTimesheets = @RequiresTimesheets  
                       WHERE P.ID = @ID AND IsDeleted = false;
                    ";

                bool result;
                result = await db.ExecuteAsync(sqlQuery, project) > 0;
                return result;
            }
        }

        public async Task<ProjectEntity> GetByAgreementTypeAsync(string agreementType)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryFirstAsync<ProjectEntity>(
                    @" SELECT *
                       FROM Projects
                       WHERE AgreementType = @agreementType
                       AND IsDeleted = false
                    ",
                new { agreementType });
            }
        }
    }
}
