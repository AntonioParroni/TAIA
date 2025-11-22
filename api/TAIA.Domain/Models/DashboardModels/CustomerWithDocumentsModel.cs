using System.Collections;
using System.Collections.Generic;
using System;
using TAIA.Domain.Entities.BaseEntities;

namespace TAIA.Domain.Models.DashboardModels
{
    public class CustomerWithDocumentsModel
    {
        public int CustomerID {get;set;}
        public string CustomerName {get;set;}
        public string TimesheetName {get;set;}
        public DateTime? TimesheetDate {get;set;}
        public DateTime? TimesheetPeriodStart {get;set;}
        public DateTime? TimesheetPeriodEnd {get;set;}
        public string InvoiceName {get;set;}
        public DateTime? InvoiceDate {get;set;}
        public DateTime? InvoicePeriodStart {get;set;}
        public DateTime? InvoicePeriodEnd {get;set;}


        public CustomerWithDocumentsModel(int customerID, string customerName, string timesheetName, DateTime? timesheetDate, DateTime? timesheetPeriodStart, DateTime? timesheetPeriodEnd,
                                          string invoiceName, DateTime? invoiceDate, DateTime? invoicePeriodStart, DateTime? invoicePeriodEnd)
        {
            CustomerID = customerID;
            CustomerName = customerName;
            TimesheetName = timesheetName;
            TimesheetDate = timesheetDate;
            TimesheetPeriodStart = timesheetPeriodStart;
            TimesheetPeriodEnd = timesheetPeriodEnd;
            InvoiceName = invoiceName;
            InvoiceDate = invoiceDate;
            InvoicePeriodStart = invoicePeriodStart;
            InvoicePeriodEnd = invoicePeriodEnd;
        }

    }
}