using System;
using System.Collections.Generic;
using Moq;
using TAIA.App.Services;
using TAIA.Domain.IRepositories;
using Xunit;
using System.Threading.Tasks;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.Models.FileModels;
using TAIA.Domain.Models.InputModels;
using System.Globalization;

namespace TAIA.App.Tests.UnitTests
{
    public class InvoiceServiceTests
    {
        private readonly InvoiceService _invoiceService;
        private readonly Mock<IInvoiceRepository> _moqInvoice;
        private readonly List<InvoiceServicesModel> _moqRatesServiceData;
        private readonly InvoiceCustomerDetailsModel _moqCustomerDetailsData;


        public InvoiceServiceTests()
        {
            _moqInvoice = new Mock<IInvoiceRepository>();
            _invoiceService = new InvoiceService(_moqInvoice.Object);
            
            _moqCustomerDetailsData = new InvoiceCustomerDetailsModel(7, "John",
                "SomeAddress", "3243242341", "SomeBank", "SomeBankAddress1", "SomeBankAddress2", "234323rwfsdf", "USD", "USA", "en-US");
            
            _moqRatesServiceData = new List<InvoiceServicesModel>
            {
                new InvoiceServicesModel("Russell Butters", "Data processing", "Architect", 500,
                    new DateTime(2021, 05, 01, 12, 30, 00), 8),
                new InvoiceServicesModel("Mathew Anderson", "Data processing", "Data Scientist", 365,
                    new DateTime(2021, 05, 01, 12, 30, 00), 16),
                new InvoiceServicesModel("Michael Jenkins", "Data processing", "Software Developer", 421,
                    new DateTime(2021, 05, 01, 12, 30, 00), 32)
            };
            
        }

        [Fact]
        public async Task GetData_InvalidData_ReturnNull()
        {
            // Arrange 
            _moqInvoice.Setup(repository => repository.GetInvoiceServices(It.IsAny<int>(),It.IsAny<DateTime>(),It.IsAny<DateTime>()))
                .ReturnsAsync(new List<InvoiceServicesModel> { });
            _moqInvoice.Setup(repository => repository.GetInvoiceCustomersDetails(It.IsAny<int>()))
                .ReturnsAsync(It.IsAny<InvoiceCustomerDetailsModel>());

            // Act
            var result = await _invoiceService.GetDataAsync(new InvoiceInputPdfModel());

            // Assert
            Assert.Null(result);
        }
        
        [Fact]
        public async Task GetData_PartiallyCorrectData_ReturnNull_NullCustomersDetails()
        {
            // Arrange 
            _moqInvoice.Setup(repository => repository.GetInvoiceServices(It.IsAny<int>(),It.IsAny<DateTime>(),It.IsAny<DateTime>()))
                .ReturnsAsync(_moqRatesServiceData);
            _moqInvoice.Setup(repository => repository.GetInvoiceCustomersDetails(It.IsAny<int>()))
                .ReturnsAsync(It.IsAny<InvoiceCustomerDetailsModel>());

            // Act
            var result = await _invoiceService.GetDataAsync(new InvoiceInputPdfModel());

            // Assert
            Assert.Null(result);
        }
        
        [Fact]
        public async Task GetData_PartiallyCorrectData_ReturnNull_NullInvoiceService()
        {
            // Arrange 
            _moqInvoice.Setup(repository => repository.GetInvoiceServices(It.IsAny<int>(),It.IsAny<DateTime>(),It.IsAny<DateTime>()))
                .ReturnsAsync(It.IsAny<List<InvoiceServicesModel>>());
            _moqInvoice.Setup(repository => repository.GetInvoiceCustomersDetails(It.IsAny<int>()))
                .ReturnsAsync(_moqCustomerDetailsData);

            // Act
            var result = await _invoiceService.GetDataAsync(new InvoiceInputPdfModel());

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetData_IncorrectData_ReturnIncorrectModel()
        {
            // Arrange
            int customerId = 5;
            string expectedTotalPrice = (123 * 8 + 467 * 16 + 321 * 32).ToString("N2", CultureInfo.GetCultureInfo(_moqCustomerDetailsData.LocaleName));
            string expectedPaymentDate = DateTime.Now.AddDays(4).ToString("d", CultureInfo.GetCultureInfo(_moqCustomerDetailsData.LocaleName));
            int generatedInvoiceId = 5;
            InvoiceInputPdfModel mockInvoiceInputPdfModel = new InvoiceInputPdfModel();
            mockInvoiceInputPdfModel.CustomerId = customerId;


            _moqInvoice.Setup(repository => repository.GetInvoiceCustomersDetails(customerId))
                .ReturnsAsync(_moqCustomerDetailsData);
            _moqInvoice.Setup(repository => repository.GetInvoiceServices(customerId,It.IsAny<DateTime>(),It.IsAny<DateTime>()))
                .ReturnsAsync(_moqRatesServiceData);
            _moqInvoice.Setup(repository => repository.AddAsync(It.IsAny<InvoiceEntity>()))
                .ReturnsAsync(generatedInvoiceId);

            // Act
            var result = await _invoiceService.GetDataAsync(mockInvoiceInputPdfModel);

            // Assert
            Assert.NotEqual("RUB", result.CustomerDetails.Currency);
            Assert.NotEqual(expectedTotalPrice, result.TotalPrice);
            Assert.NotEqual("SomeType", result.DocumentType);
            Assert.NotEqual(expectedPaymentDate, result.PaymentPeriod);
        }
        
        [Fact]
        public async Task GetData_AllCorrectData_ReturnCorrectModel()
        {
            // Arrange
            int customerId = 5;
            string expectedTotalPrice = (500 * 8 + 365 * 16 + 421 * 32).ToString("N2", CultureInfo.GetCultureInfo(_moqCustomerDetailsData.LocaleName));
            string expectedPaymentDate = DateTime.Now.AddDays(7).ToString("d", CultureInfo.GetCultureInfo(_moqCustomerDetailsData.LocaleName));
            InvoiceInputPdfModel mockInvoiceInputPdfModel = new InvoiceInputPdfModel();
            mockInvoiceInputPdfModel.CustomerId = customerId;
            
            _moqInvoice.Setup(repository => repository.GetInvoiceCustomersDetails(customerId))
                .ReturnsAsync(_moqCustomerDetailsData);
            _moqInvoice.Setup(repository => repository.GetInvoiceServices(customerId,It.IsAny<DateTime>(),It.IsAny<DateTime>()))
                .ReturnsAsync(_moqRatesServiceData);
         

            // Act
            var result = await _invoiceService.GetDataAsync(mockInvoiceInputPdfModel);

            // Assert
            Assert.Equal("USD", result.CustomerDetails.Currency);
            Assert.Equal(expectedTotalPrice, result.TotalPrice);
            Assert.Equal("Invoice", result.DocumentType);
            Assert.Equal(expectedPaymentDate, result.PaymentPeriod);
        }

        [Fact]
        public async Task GetData_GeneratedInvoice_ReturnCorrectInvoiceId()
        {
            // Arrange
            int newInvoiceNumber = 5;
            InvoiceInputPdfModel mockInvoiceInputPdfModel = new InvoiceInputPdfModel();
            mockInvoiceInputPdfModel.InvoiceNumber = newInvoiceNumber;
            
            _moqInvoice.Setup(repository => repository.GetInvoiceCustomersDetails(It.IsAny<int>()))
                .ReturnsAsync(_moqCustomerDetailsData);
            _moqInvoice.Setup(repository => repository.GetInvoiceServices(It.IsAny<int>(),It.IsAny<DateTime>(),It.IsAny<DateTime>()))
                .ReturnsAsync(_moqRatesServiceData);
            
            // Act
            var result = await _invoiceService.GetDataAsync(mockInvoiceInputPdfModel);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(newInvoiceNumber, result.InvoiceNumber);
        }
    }
}