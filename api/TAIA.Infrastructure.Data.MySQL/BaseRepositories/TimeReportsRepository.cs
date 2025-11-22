using Dapper;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper.Contrib.Extensions;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IRepositories;

namespace TAIA.Infrastructure.Data.MySQL.BaseRepositories
{
    public class TimeReportsRepository : ITimeReportsRepository
    {
        private readonly string connectionString;

        public TimeReportsRepository(string conn)
        {
            connectionString = conn;
        }

        public async Task<bool> CreateAsync(TimeReportEntity timeReport)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = "INSERT INTO TimeReports (FileName, FormatType, UploadDate, UploadedBy) " +
                                  "VALUES(@FileName, @FormatType, @UploadDate, @UploadedBy)";

                bool result = false;
                result = await db.ExecuteAsync(sqlQuery, timeReport) > 0;
                return result;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.ExecuteAsync("DELETE FROM TimeReports WHERE TimeReports.TimeReportID = @id", new { id }) > 0;
            }
        }

        public async Task<bool> DeleteReportedHoursAsync(ReportedHoursEntity reportedHoursEntity)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.ExecuteAsync("DELETE FROM ReportedHours WHERE TimeReportID = @TimeReportID",
                    new { reportedHoursEntity.TimeReportID }) > 0;
            }
        }

        public async Task<TimeReportEntity> GetAsync(int id)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryFirstOrDefaultAsync<TimeReportEntity>(
                    "SELECT * FROM TimeReports WHERE TimeReportID = @id", new { id });
            }
        }

        public async Task<IEnumerable<TimeReportEntity>> GetAllAsync()
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryAsync<TimeReportEntity>("SELECT * FROM TimeReports");
            }
        }

        public async Task<bool> UpdateAsync(int id, TimeReportEntity timeReport)
        {
            timeReport.ID = id;

            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = "UPDATE TimeReports SET " + "FileName = @FileName, " + "FormatType = @FormatType, " +
                                  "UploadDate = @UploadDate, " + "UploadedBy = @UploadedBy " + "WHERE ID = @ID";

                bool result = false;
                result = await db.ExecuteAsync(sqlQuery, timeReport) > 0;
                return result;
            }
        }
        
        public async Task<int> SaveCollectionAsync(List<TimeReportEntity> collection)
        {
            int timeReportsSaved = 0;

            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                db.Open();
                using (IDbTransaction dbTransaction = db.BeginTransaction())
                {
                    foreach (var timeReport in collection)
                    {
                        int timeReportId =
                            await db.InsertAsync<TimeReportEntity>(timeReport); // getting our TimeReport ID
                        timeReportsSaved++; // increasing our counter
                        foreach (var reportedHours in timeReport.ReportedHoursEntities)
                        {
                            reportedHours.TimeReportID =
                                timeReportId; // adding our TimeReport ID to out ReportedHours
                        }

                        await db.InsertAsync<List<ReportedHoursEntity>>(timeReport
                            .ReportedHoursEntities); // pushing ReportedHours with a valid ReportedHours ID
                    }

                    dbTransaction.Commit();
                }

                db.Close();
            }

            return timeReportsSaved;
        }
    }
}