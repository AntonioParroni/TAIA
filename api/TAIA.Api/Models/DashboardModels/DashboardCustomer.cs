using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace TAIA.Api.Models.DashboardModels
{
    public class DashboardCustomer
    {
        public int CustomerID {get;set;}
        public string CustomerName {get;set;}
        public IEnumerable<DashboardTimesheet> Timesheets {get;set;}
        public IEnumerable<DashboardInvoice> Invoices {get;set;}
        public long TimesheetsNumber {get;set;}
        public long InvoicesNumber {get;set;}

        public DashboardCustomer (int customerID, string customerName, IEnumerable<DashboardTimesheet> timesheets, IEnumerable<DashboardInvoice> invoices){
            CustomerID = customerID;
            CustomerName = customerName;
            Timesheets = timesheets;
            Invoices = invoices;
            TimesheetsNumber = timesheets.Count();
            InvoicesNumber = invoices.Count();
        }
    }
}