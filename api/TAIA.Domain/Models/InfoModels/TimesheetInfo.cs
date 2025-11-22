using System;

namespace TAIA.Domain.Models.InfoModels
{
    public class TimesheetInfo
    {
        public TimesheetInfo(int id, string customerName, int customerId, string timesheetName,
                               DateTime timesheetDate, string downloadLink, DateTime periodStart, DateTime periodEnd, bool isDeleted = false)
        {
            ID = id;
            CustomerName = customerName;
            CustomerID = customerId;
            TimesheetName = timesheetName;
            TimesheetDate = timesheetDate;
            DownloadLink = downloadLink;
            PeriodStart  = periodStart;
            PeriodEnd = periodEnd;
            IsDeleted = isDeleted;
        }

        public int ID { get; set; }
        public int CustomerID { get; set; } 
        public string CustomerName {get;set;}
        public string TimesheetName { get; set; }
        public DateTime TimesheetDate { get; set; }
        public string DownloadLink { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public bool IsDeleted {get;set;}
    }
    
}