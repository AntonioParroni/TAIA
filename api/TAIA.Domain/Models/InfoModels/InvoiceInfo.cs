using System;

namespace TAIA.Domain.Models.InfoModels
{
    public class InvoiceInfo
    {
        public InvoiceInfo(int id, string customerName, int customerId, string invoiceName,
            DateTime invoiceDate, DateTime createdDate, string downloadLink, DateTime periodStart, DateTime periodEnd, bool isDeleted = false)
        {
            ID = id;
            CustomerName = customerName;
            CustomerID = customerId;
            InvoiceName = invoiceName;
            InvoiceDate = invoiceDate;
            CreatedDate = createdDate;
            DownloadLink = downloadLink;
            PeriodStart  = periodStart;
            PeriodEnd = periodEnd;
            IsDeleted = isDeleted;
        }

        public int ID { get; set; }
        public int CustomerID { get; set; } 
        public string CustomerName {get;set;}
        public string InvoiceName { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime CreatedDate { get; set; }

        public string DownloadLink { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public bool IsDeleted {get;set;}
    }
}
