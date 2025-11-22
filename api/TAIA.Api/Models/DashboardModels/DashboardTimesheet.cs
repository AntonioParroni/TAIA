using System;

namespace TAIA.Api.Models.DashboardModels
{
    public class DashboardTimesheet
    {
        public string TimesheetName {get;set;}
        public DateTime? TimesheetDate {get;set;}
        public DateTime? PeriodStart {get;set;}
        public DateTime? PeriodEnd {get;set;}

        public DashboardTimesheet (string timesheetName, DateTime? timesheetDate, DateTime? periodStart, DateTime? periodEnd){
            TimesheetName = timesheetName;
            TimesheetDate = timesheetDate;
            PeriodStart = periodStart;
            PeriodEnd = periodEnd;
        }   
    }
}