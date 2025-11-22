using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using MySql.Data.MySqlClient;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IRepositories;
using TAIA.Domain.Models.DashboardModels;

namespace TAIA.Infrastructure.Data.MySQL.BaseRepositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly string _connectionString;

        public DashboardRepository(string conn)
        {
            _connectionString = conn;
        }
        public async Task<IEnumerable<CustomerWithDocumentsModel>> GetAllCustomersWithDocumentsAsync()
        {
            using (IDbConnection db = new MySqlConnection(_connectionString))
            {
                return await db.QueryAsync<CustomerWithDocumentsModel>(
                    @"SELECT DISTINCTROW Customers.ID as CustomerID, Customers.CustomerName, Timesheets.TimesheetName, Timesheets.TimesheetDate,
                             Timesheets.PeriodStart as TimesheetPeriodStart, Timesheets.PeriodEnd as TimesheetPeriodEnd,
                             Invoices.InvoiceName, Invoices.InvoiceDate as InvoiceDate, Invoices.PeriodStart as InvoicePeriodStart, Invoices.PeriodEnd as InvoicePeriodEnd
                      FROM Customers
                      LEFT JOIN Timesheets ON Customers.ID = Timesheets.CustomerID
                      LEFT JOIN Invoices ON Customers.ID = Invoices.CustomerID 
                      WHERE Customers.IsDeleted = false
                    ");
                                          
            }
        }

        public async Task<MonthlyProgressModel> GetMonthlyProgressAsync()
        {
            using (IDbConnection db = new MySqlConnection(_connectionString))
            {
                return await db.QueryFirstOrDefaultAsync<MonthlyProgressModel>(
                    @" SELECT *
                       FROM
                      (SELECT SUM(ReportedHours.Hours) AS TotalHoursCurrentMonth, COUNT(DISTINCT(People.ID)) AS TotalPeopleCurrentMonth
                       FROM People
                       JOIN ReportedHours on People.ID = ReportedHours.PersonID
	                        AND YEAR(ReportedHours.WorkDate) = YEAR(CURRENT_DATE - INTERVAL 1 MONTH)
	                        AND MONTH(ReportedHours.WorkDate) = MONTH(CURRENT_DATE - INTERVAL 1 MONTH)
						WHERE People.IsDeleted = false) as CurrentMonthInfo
                       ,
                      (SELECT COUNT(DISTINCT(PeopleAndProjects.ProjectID)) AS TotalProjectsCurrentMonth
                       FROM People
                       JOIN ReportedHours ON People.ID = ReportedHours.PersonID
	                        AND YEAR(ReportedHours.WorkDate) = YEAR(CURRENT_DATE - INTERVAL 1 MONTH)
	                        AND MONTH(ReportedHours.WorkDate) = MONTH(CURRENT_DATE - INTERVAL 1 MONTH)
                       JOIN PeopleAndProjects ON People.ID = PeopleAndProjects.PersonID
                       WHERE People.IsDeleted = false AND PeopleAndProjects.IsDeleted = false) as CurrentProjects
                       ,
                      (SELECT SUM(ReportedHours.Hours) AS TotalHoursLastMonth, COUNT(DISTINCT(People.ID)) AS TotalPeopleLastMonth
                       FROM People
                       JOIN ReportedHours ON People.ID = ReportedHours.PersonID
	                        AND YEAR(ReportedHours.WorkDate) = YEAR(CURRENT_DATE - INTERVAL 2 MONTH)
	                        AND MONTH(ReportedHours.WorkDate) = MONTH(CURRENT_DATE - INTERVAL 2 MONTH)
						WHERE People.IsDeleted = false) AS LastMonthInfo
                       ,
                      (SELECT COUNT(DISTINCT(PeopleAndProjects.ProjectID)) AS TotalProjectsLastMonth
                       FROM People
                       JOIN ReportedHours ON People.ID = ReportedHours.PersonID
	                        AND YEAR(ReportedHours.WorkDate) = YEAR(CURRENT_DATE - INTERVAL 2 MONTH)
	                        AND MONTH(ReportedHours.WorkDate) = MONTH(CURRENT_DATE - INTERVAL 2 MONTH)
                       JOIN PeopleAndProjects ON People.ID = PeopleAndProjects.PersonID
                       WHERE People.IsDeleted = false AND PeopleAndProjects.IsDeleted = false) AS LastMonthProjects
                    "
                );
            }
        }
    }
}