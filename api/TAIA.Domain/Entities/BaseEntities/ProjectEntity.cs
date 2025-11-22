using System;
using Dapper.Contrib.Extensions;

namespace TAIA.Domain.Entities.BaseEntities
{
    [Table("Projects")]
    public class ProjectEntity : BaseEntity
    {
        public ProjectEntity(int id, int customerID, string agreementType, DateTime agreementDate, int paidInDays,
            bool requiresInvoices, bool requiresTimesheets, bool isDeleted = false)
        {
            ID = id;
            CustomerID = customerID;
            AgreementType = agreementType;
            AgreementDate = agreementDate.Date;
            PaidInDays = paidInDays;
            RequiresInvoices = requiresInvoices;
            RequiresTimesheets = requiresTimesheets;
            IsDeleted = isDeleted;
        }
        
        public int CustomerID { get; set; } // foreign key Customer.ID
        public string AgreementType { get; set; }
        public DateTime AgreementDate { get; set; }
        public int PaidInDays { get; set; }
        public bool RequiresInvoices { get; set; }
        public bool RequiresTimesheets { get; set; }
        public bool IsDeleted {get;set;}
    }
}
