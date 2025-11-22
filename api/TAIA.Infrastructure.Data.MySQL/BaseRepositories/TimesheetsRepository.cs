using System;
using Dapper;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IRepositories;
using TAIA.Domain.Models.FileModels;
using TAIA.Domain.Models;
using TAIA.Domain.Models.InfoModels;

namespace TAIA.Infrastructure.Data.MySQL.BaseRepositories
{
    public class TimesheetsRepository : ITimesheetsRepository
    {
        private readonly string connectionString;

        public TimesheetsRepository(string conn)
        {
            connectionString = conn;
        }

        public async Task<bool> CreateAsync(TimesheetEntity entity)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = "INSERT INTO Timesheets (CustomerID, TimesheetName, TimesheetDate, DownloadLink, PeriodStart, PeriodEnd) " +
                    "VALUES(@CustomerID, @TimesheetName, @TimesheetDate, @DownloadLink, @PeriodStart, @PeriodEnd)";

                bool result = false;
                result = await db.ExecuteAsync(sqlQuery, entity) > 0;
                return result;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.ExecuteAsync("UPDATE Timesheets SET IsDeleted = true WHERE ID = @id", new { id }) > 0;
            }
        }

        public async Task<TimesheetEntity> GetAsync(int id)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryFirstOrDefaultAsync<TimesheetEntity>("SELECT * FROM Timesheets WHERE ID = @id AND IsDeleted = false", new { id });
            }
        }

        public async Task<IEnumerable<TimesheetEntity>> GetAllAsync()
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryAsync<TimesheetEntity>("SELECT * FROM Timesheets WHERE IsDeleted = false");
            }
        }

        public async Task<bool> UpdateAsync(int id, TimesheetEntity entity)
        {
            entity.ID = id;
            
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = 
                    @"UPDATE Timesheets 
                      SET CustomerID = @CustomerID, 
                          TimesheetName = @TimesheetName,
                          TimesheetDate = @TimesheetDate,
                          DownloadLink = @DownloadLink 
                          PeriodStart = @PeriodStart
                          PeriodEnd = @PeriodEnd
                          WHERE ID = @ID
                       WHERE IsDeleted = false
                    ";

                bool result = false;
                result = await db.ExecuteAsync(sqlQuery, entity) > 0;
                return result;
            }
        }

        public async Task<IEnumerable<TimesheetServiceModel>> GetTimesheetServices(int customerId, DateTime startDate, DateTime endDate){

            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryAsync<TimesheetServiceModel>(
                  @" Select People.PersonName as Contractor, Positions.PositionName as ServiceType, CustomerRateCards.Rate as HourlyRate, Customers.Currency as Currency,
                       SUM(ReportedHours.Hours) as MonthlyHour, Countries.LocaleName
                       FROM Customers
                       JOIN Projects
                            ON Customers.ID = Projects.CustomerID
                       JOIN PeopleAndProjects
                            ON Projects.ID = PeopleAndProjects.ProjectID
                       JOIN People
                            ON People.ID = PeopleAndProjects.PersonID
                       JOIN Positions
	                        ON Positions.ID = People.PositionID
		               JOIN CustomerRateCards 
			                ON CustomerRateCards.PositionID = People.PositionID AND CustomerRateCards.ProjectID = Projects.ID
		               JOIN ReportedHours 
		                    ON ReportedHours.PersonID = People.ID AND ReportedHours.ProjectID = Projects.ID
                       JOIN Countries
							ON Countries.ID = Customers.CountryID
                            WHERE Customers.ID = @customerId AND ReportedHours.WorkDate>= @startDate
                            AND ReportedHours.WorkDate <= @endDate
                            AND Customers.IsDeleted = false
                            AND ReportedHours.Hours > 0
                            AND CustomerRateCards.Rate > 0
                            AND Projects.RequiresTimesheets = true
                            GROUP BY People.ID, Projects.ID, Contractor, ServiceType, HourlyRate, Currency", new {customerId, startDate, endDate});
            }

        }

        public async Task<IEnumerable<TimesheetInfo>> GetAllDataAsync(){
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryAsync<TimesheetInfo>(
                    @"SELECT Timesheets.ID, Customers.CustomerName, Timesheets.CustomerID, Timesheets.TimesheetName,
                             Timesheets.TimesheetDate, Timesheets.DownloadLink, Timesheets.PeriodStart, Timesheets.PeriodEnd,
                             Timesheets.IsDeleted
                      FROM Timesheets 
                      JOIN Customers ON Customers.ID = Timesheets.CustomerID
                      WHERE Customers.IsDeleted = false AND Timesheets.IsDeleted = false
                    ");
            }
        }

        public async Task<int> GetNextTimesheetNumber(int customerId)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                 return await db.QuerySingleAsync<int>(
                    @" SELECT Count(Timesheets.ID)+1 AS Count 
                       FROM Timesheets 
                       RIGHT JOIN Customers on Customers.ID = Timesheets.CustomerID
                       WHERE Customers.ID = @customerId", new {customerId});
            }
        }
    }
}
