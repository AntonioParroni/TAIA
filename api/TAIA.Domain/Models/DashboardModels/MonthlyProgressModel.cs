using System;
using System.Text.RegularExpressions;
namespace TAIA.Domain.Models.DashboardModels
{
    public class MonthlyProgressModel
    {
        public double TotalHoursCurrentMonth {get;set;}
        public long TotalPeopleCurrentMonth {get;set;}
        public long TotalProjectsCurrentMonth {get;set;}
        public double TotalHoursLastMonth {get;set;}
        public long TotalPeopleLastMonth {get;set;}
        public long TotalProjectsLastMonth {get;set;}
        public double HoursProgress {get;set;}
        public double PeopleProgress {get;set;}
        public double ProjectsProgress {get;set;}

        public MonthlyProgressModel (double totalHoursCurrentMonth, long totalPeopleCurrentMonth, long totalProjectsCurrentMonth,
                                  double totalHoursLastMonth, long totalPeopleLastMonth, long totalProjectsLastMonth)
        {
            TotalHoursCurrentMonth = totalHoursCurrentMonth;
            TotalPeopleCurrentMonth = totalPeopleCurrentMonth;
            TotalProjectsCurrentMonth = totalProjectsCurrentMonth;
            TotalHoursLastMonth = totalHoursLastMonth;
            TotalPeopleLastMonth = totalPeopleLastMonth;
            TotalProjectsLastMonth = totalProjectsLastMonth;
            HoursProgress = totalHoursLastMonth > 0 ? Math.Round(totalHoursCurrentMonth/totalHoursLastMonth * 100 - 100.00, 2) : 0;
            PeopleProgress = totalPeopleLastMonth > 0 ? Math.Round(((double)totalPeopleCurrentMonth/(double)totalPeopleLastMonth)*100, 2) - 100 : 0;
            ProjectsProgress = totalProjectsLastMonth > 0 ? Math.Round((double)totalProjectsCurrentMonth/(double)totalProjectsLastMonth*100, 2) - 100 : 0;
        }
    }
}