using System;
using Dapper;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper.Contrib.Extensions;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IRepositories;
using TAIA.Domain.Models.FileModels;
using TAIA.Domain.Models.InfoModels;

namespace TAIA.Infrastructure.Data.MySQL.BaseRepositories
{
    public class InvoicesRepository : IInvoiceRepository
    {
        private readonly string connectionString;

        public InvoicesRepository(string conn)
        {
            connectionString = conn;
        }

        public async Task<bool> CreateAsync(InvoiceEntity entity)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery =
                    @"INSERT INTO Invoices (CustomerID, InvoiceName, InvoiceDate, CreatedDate, DownloadLink, PeriodStart, PeriodEnd)
                    VALUES(@CustomerID, @InvoiceName, @InvoiceDate, @CreatedDate, @DownloadLink, @PeriodStart, @PeriodEnd)";

                bool result = false;
                result = await db.ExecuteAsync(sqlQuery, entity) > 0;
                return result;
            }
        }

        public async Task<int> AddAsync(InvoiceEntity entity)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.InsertAsync<InvoiceEntity>(entity);
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.ExecuteAsync("UPDATE Invoices SET IsDeleted = true WHERE ID = @id", new { id }) > 0;
            }
        }

        public async Task<InvoiceEntity> GetAsync(int id)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryFirstOrDefaultAsync<InvoiceEntity>(
                    "SELECT * FROM Invoices WHERE ID = @id AND IsDeleted = false", new { id });
            }
        }

        public async Task<IEnumerable<InvoiceEntity>> GetAllAsync()
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return await db.QueryAsync<InvoiceEntity>("SELECT * FROM Invoices WHERE IsDeleted = false");
            }
        }

        public async Task<bool> UpdateAsync(int id, InvoiceEntity entity)
        {
            entity.ID = id;

            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery = @"UPDATE Invoices 
                       SET CustomerID = @CustomerID,
                           InvoiceName = @InvoiceName, 
                           InvoiceDate = @InvoiceDate, 
                           CreatedDate = @CreatedDate,
                           DownloadLink = @DownloadLink, 
                           PeriodStart = @PeriodStart,
                           PeriodEnd = @PeriodEnd
                       WHERE ID = @ID
                       AND IsDeleted = false
                    ";

                bool result = false;
                result = await db.ExecuteAsync(sqlQuery, entity) > 0;
                return result;
            }
        }

        public async Task<IEnumerable<InvoiceServicesModel>> GetInvoiceServices(int customerId, DateTime startDate,
            DateTime endDate)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery =
                    @"SELECT P2.PersonName, P.AgreementType, P3.PositionName, CRC.Rate, CRC.SignoffDate, SUM(RH.Hours) AS Hours FROM Customers C 
                    LEFT JOIN Projects P 
                     on C.ID = P.CustomerID 
                     LEFT JOIN PeopleAndProjects PAP 
                     on P.ID = PAP.ProjectID
                     LEFT JOIN People P2 
                     on PAP.PersonID = P2.ID 
                     LEFT JOIN CustomerRateCards CRC 
                     on P.ID = CRC.ProjectID AND CRC.PositionID = P2.PositionID
                     LEFT JOIN ReportedHours RH 
                     on P2.ID = RH.PersonID AND RH.ProjectID = P.ID
                     LEFT JOIN Positions P3 
                     on P3.ID = P2.PositionID 
                     WHERE P.RequiresInvoices = true AND C.ID = @customerId AND RH.Hours > 0 AND CRC.Rate > 0 AND RH.WorkDate>= @startDate AND RH.WorkDate <= @endDate AND C.IsDeleted = false
                     GROUP BY P.AgreementType, CRC.Rate, P2.PersonName, P3.PositionName, CRC.SignoffDate";

                return await db.QueryAsync<InvoiceServicesModel>(sqlQuery, new { customerId, startDate, endDate });
            }
        }

        public async Task<InvoiceCustomerDetailsModel> GetInvoiceCustomersDetails(int customerId)
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                string sqlQuery =
                    @"SELECT P.PaidInDays, C.CustomerName, C.Address, C.Phone, C.BankName, C.BankAddress1, C.BankAddress2, C.SWIFT, C.Currency,
                             Countries.Country, Countries.LocaleName
                      FROM Customers C
                      JOIN Projects P on C.ID = P.CustomerID AND P.RequiresInvoices = true
                      JOIN Countries ON Countries.ID = C.CountryID
                      WHERE C.ID = @customerId";
                return await db.QueryFirstOrDefaultAsync<InvoiceCustomerDetailsModel>(sqlQuery, new { customerId });
            }
        }

        public async Task<IEnumerable<InvoiceInfo>> GetInvoiceInfoData()
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                return  await db.QueryAsync<InvoiceInfo>(
                    @"SELECT Invoices.ID, Customers.CustomerName, Invoices.CustomerID, Invoices.InvoiceName,
                            Invoices.InvoiceDate, Invoices.CreatedDate ,Invoices.DownloadLink, Invoices.PeriodStart, Invoices.PeriodEnd, Invoices.IsDeleted
                            FROM Invoices
                            JOIN Customers ON Customers.ID = Invoices.CustomerID
                            WHERE Customers.IsDeleted = false AND Invoices.IsDeleted = false;
                    ");
            }
        }
        
        public async Task<IEnumerable<InvoiceCustomerCounter>> GetInvoiceCustomerCounterData()
        {
            using (IDbConnection db = new MySqlConnection(connectionString))
            {
                 return await db.QueryAsync<InvoiceCustomerCounter>(
                    @" SELECT C.CustomerName, Count(I.ID) AS Count FROM Invoices I
                                RIGHT JOIN Customers C on C.ID = I.CustomerID
                                GROUP BY C.CustomerName");
            }
        }
    }
}