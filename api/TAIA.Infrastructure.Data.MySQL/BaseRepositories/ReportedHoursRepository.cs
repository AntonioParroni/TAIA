using Dapper;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IRepositories;
using TAIA.Domain.Models.InfoModels;

namespace TAIA.Infrastructure.Data.MySQL.BaseRepositories
{
    public class ReportedHoursRepository : IReportedHoursRepository
    {
        private readonly string connectionString;

        public ReportedHoursRepository(string conn)
        {
            connectionString = conn;
        }

        public async Task<bool> CreateAsync(ReportedHoursEntity reportedHours)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = @"INSERT INTO ReportedHours (TimeReportFileID, PersonID, ProjectID, WorkDate, Hours)
                                    VALUES (@TimeReportFileID, @PersonID, @ProjectID, @WorkDate, @Hours)";

                bool result = false;
                result = await db.ExecuteAsync(sqlQuery, reportedHours) > 0;
                return result;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.ExecuteAsync("DELETE FROM ReportedHours WHERE ID = @id", new { id }) > 0;
            }
        }

        public async Task<ReportedHoursEntity> GetAsync(int id)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryFirstOrDefaultAsync<ReportedHoursEntity>(
                    "SELECT * FROM ReportedHours WHERE ID = @id", new { id });
            }
        }

        public async Task<IEnumerable<ReportedHoursEntity>> GetAllAsync()
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryAsync<ReportedHoursEntity>("SELECT * FROM ReportedHours");
            }
        }

        public async Task<IEnumerable<ReportedHoursInfo>> GetAllDataAsync(DateTime? dateStart, DateTime? dateEnd){
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryAsync<ReportedHoursInfo>(
                @"SELECT Customers.CustomerName as Customer, Projects.AgreementType, TimeReports.FileName as TimeReport,
	                     People.PersonName as Person, ReportedHours.Hours, ReportedHours.WorkDate as Date
                  FROM ReportedHours
                  JOIN Projects ON Projects.ID = ReportedHours.ProjectID
                  JOIN Customers ON Customers.ID = Projects.CustomerID
                  JOIN TimeReports ON TimeReports.TimeReportID = ReportedHours.TimeReportID
                  JOIN People ON People.ID = ReportedHours.PersonID
                  AND Projects.IsDeleted = false
                  AND Customers.IsDeleted = false
                  AND People.IsDeleted = false
                  WHERE (@dateStart IS NULL OR ReportedHours.WorkDate >= @dateStart) 
                  AND (@dateEnd IS NULL OR ReportedHours.WorkDate <= @dateEnd)", new {dateStart, dateEnd});
            }
        }

        public async Task<bool> UpdateAsync(int id, ReportedHoursEntity reportedHours)
        {
            reportedHours.ID = id;

            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = "UPDATE ReportedHours SET " +
                    "TimeReportFileID = @TimeReportFileID, " +
                    "PersonID = @PersonID, " +
                    "ProjectID = @ProjectID, " +
                    "WorkDate = @WorkDate, " +
                    "Hours = @Hours " +
                    "WHERE ID = @ID";

                bool result = false;
                result = await db.ExecuteAsync(sqlQuery, reportedHours) > 0;
                return result;
            }
        }

    }
}
