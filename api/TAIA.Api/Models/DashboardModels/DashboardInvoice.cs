using System;
namespace TAIA.Api.Models.DashboardModels
{
    public class DashboardInvoice
    {
        public string InvoiceName {get;set;}
        public DateTime? InvoiceDate {get;set;}
        public DateTime? PeriodStart {get;set;}
        public DateTime? PeriodEnd {get;set;}

        public DashboardInvoice (string invoiceName, DateTime? invoiceDate, DateTime? periodStart, DateTime? periodEnd){
            InvoiceName = invoiceName;
            InvoiceDate = invoiceDate;
            PeriodStart = periodStart;
            PeriodEnd = periodEnd;
        }   
    }
}