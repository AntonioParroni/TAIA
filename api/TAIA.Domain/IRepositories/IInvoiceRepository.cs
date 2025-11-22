using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.Models.FileModels;
using TAIA.Domain.Models.InfoModels;

namespace TAIA.Domain.IRepositories
{
    public interface IInvoiceRepository : IBaseRepository<InvoiceEntity>
    {
        Task<int> AddAsync(InvoiceEntity entity);
        Task<IEnumerable<InvoiceServicesModel>> GetInvoiceServices(int customerId, DateTime startDate, DateTime endDate);
        Task<InvoiceCustomerDetailsModel> GetInvoiceCustomersDetails(int customerId);
        Task<IEnumerable<InvoiceInfo>> GetInvoiceInfoData();
        Task<IEnumerable<InvoiceCustomerCounter>> GetInvoiceCustomerCounterData();

    }
}