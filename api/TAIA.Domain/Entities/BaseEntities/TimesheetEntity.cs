using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace TAIA.Domain.Entities.BaseEntities
{
    [Table ("Timesheets")]
    public class TimesheetEntity : BaseEntity
    {
        public TimesheetEntity(int id, int customerId, string timesheetName,
            DateTime timesheetDate, string downloadLink, DateTime periodStart, DateTime periodEnd, bool isDeleted = false)
        {
            ID = id;
            CustomerID = customerId;
            TimesheetName = timesheetName;
            TimesheetDate = timesheetDate;
            DownloadLink = downloadLink;
            PeriodStart  = periodStart;
            PeriodEnd = periodEnd;
            IsDeleted = isDeleted;
        }

        public int CustomerID { get; set; } // foreign key Customer.ID
        public string TimesheetName { get; set; }
        public DateTime TimesheetDate { get; set; }
        public string DownloadLink { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public bool IsDeleted {get;set;}
    }
}
