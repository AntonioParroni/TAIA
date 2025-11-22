using System;
using Dapper.Contrib.Extensions;

namespace TAIA.Domain.Entities.BaseEntities
{
    [Table("Invoices")]

    public class InvoiceEntity : BaseEntity
    {
        public InvoiceEntity(int id, int customerID, string invoiceName,
            DateTime invoiceDate, DateTime createdDate, string downloadLink, DateTime periodStart, DateTime periodEnd, bool isDeleted = false)
        {
            ID = id;
            CustomerID = customerID;
            InvoiceName = invoiceName;
            InvoiceDate = invoiceDate;
            CreatedDate = createdDate;
            DownloadLink = downloadLink;
            PeriodStart = periodStart;
            PeriodEnd = periodEnd;
            IsDeleted = isDeleted;
        }
        public InvoiceEntity(int customerID, string invoiceName,
            DateTime invoiceDate, DateTime periodStart, DateTime periodEnd, bool isDeleted = false)
        {
            CustomerID = customerID;
            InvoiceName = invoiceName;
            InvoiceDate = invoiceDate;
            CreatedDate = DateTime.Now;
            PeriodStart = periodStart;
            PeriodEnd = periodEnd;
            IsDeleted = isDeleted;
        }

        public int CustomerID { get; set; } // foreign key Customer.ID
        public string InvoiceName { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime CreatedDate { get; set; }

        public string DownloadLink { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public bool IsDeleted {get;set;}
    }
}
