using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using System;
using Moq;
using TAIA.App.Services;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IRepositories;
using Xunit;
using System.Threading.Tasks;
using TAIA.Domain.Models.FileModels;
using TAIA.Domain.Models.InputModels;

namespace TAIA.App.Tests.UnitTests
{
    public class TimesheetServiceTests
    {
        private readonly TimesheetService _timesheetService;

        private readonly Mock<ICustomersRepository> _moqCustomers;
        private readonly Mock<ITimesheetsRepository> _moqTimesheets;

        public TimesheetServiceTests()
        {
            _moqCustomers = new Mock<ICustomersRepository>();
            _moqTimesheets = new Mock<ITimesheetsRepository>();
            _timesheetService = new TimesheetService(_moqCustomers.Object, _moqTimesheets.Object);
        }

        [Fact]
        public async Task GetData_InvalidCustomerAndDate_ReturnNull()
        {
            // Arrange
            TimesheetInputPdfModel mockTimesheetInputPdfModel = new TimesheetInputPdfModel();
            mockTimesheetInputPdfModel.CustomerId = 1;
            mockTimesheetInputPdfModel.StartDate = DateTime.Now;
            mockTimesheetInputPdfModel.EndDate = mockTimesheetInputPdfModel.StartDate.AddMonths(1);

            _moqTimesheets.Setup(repository => repository.GetTimesheetServices(mockTimesheetInputPdfModel.CustomerId, mockTimesheetInputPdfModel.StartDate, mockTimesheetInputPdfModel.EndDate))
                .ReturnsAsync(new List<TimesheetServiceModel>{});

            // Act
            var result = await _timesheetService.GetDataAsync(mockTimesheetInputPdfModel);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetData_ValidParams_ReturnValidModel()
        {
            // Arrange
            TimesheetInputPdfModel mockTimesheetInputPdfModel = new TimesheetInputPdfModel();
            mockTimesheetInputPdfModel.CustomerId = 1;
            mockTimesheetInputPdfModel.StartDate = DateTime.Now;
            mockTimesheetInputPdfModel.EndDate = mockTimesheetInputPdfModel.StartDate.AddMonths(1);
            string localeName = "fr-FR";
            var customer = new CustomerEntity(mockTimesheetInputPdfModel.CustomerId, "Customer1", "Address1", "Phone1", "Bank1", "BankAddress1", "BankAddress2", "Swift1", "EUR", 2);


            var serviceModels = new List<TimesheetServiceModel>
            {
                new("Constractor1", "ServiceType1", 10, "EUR", 100, localeName)
            };
            _moqCustomers.Setup(repository => repository.GetAsync(mockTimesheetInputPdfModel.CustomerId))
                .ReturnsAsync(customer);

            _moqTimesheets.Setup(repository => repository.GetTimesheetServices(mockTimesheetInputPdfModel.CustomerId, mockTimesheetInputPdfModel.StartDate, mockTimesheetInputPdfModel.EndDate))
                .ReturnsAsync(serviceModels);

            // Act
            var result = await _timesheetService.GetDataAsync(mockTimesheetInputPdfModel);
            // Assert
            Assert.Equal(customer.ID, result.Customer.ID);
            Assert.Equal("EUR", result.Currency);
            Assert.Single(result.Services);
            Assert.Equal(mockTimesheetInputPdfModel.StartDate.ToString("d", CultureInfo.GetCultureInfo(localeName)), result.PeriodStart);
            Assert.Equal(mockTimesheetInputPdfModel.EndDate.ToString("d", CultureInfo.GetCultureInfo(localeName)), result.PeriodEnd);
        }
    }
}