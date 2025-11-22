using System;

namespace TAIA.Domain.Models.InfoModels
{
    public class ProjectInfo
    {
        public ProjectInfo(int id, int customerId, string customerName, string agreementType,
            DateTime agreementDate, int paidInDays, bool requiresInvoices, bool requiresTimesheets, bool isDeleted = false)
        {
            ID = id;
            CustomerId = customerId;
            CustomerName = customerName;
            AgreementType = agreementType;
            AgreementDate = agreementDate;
            PaidInDays = paidInDays;
            RequiresInvoices  = requiresInvoices;
            RequiresTimesheets = requiresTimesheets;
            IsDeleted = isDeleted;
        }
        
        public int ID { get; set; }
        public int CustomerId { get; set; } 
        public string CustomerName {get;set;}
        public string AgreementType { get; set; }
        public DateTime AgreementDate { get; set; }
        public int PaidInDays { get; set; }
        public bool RequiresInvoices { get; set; }
        public bool RequiresTimesheets { get; set; }
        public bool IsDeleted {get;set;}
    }
}