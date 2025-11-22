using System.Data;
using System.Globalization;
using TAIA.Domain.Extensions;

namespace TAIA.Domain.Models.FileModels
{
    public class TimesheetServiceModel
    {
        public string ServiceType { get; set; }
        public string Contractor { get; set; }
        public double MonthlyHour { get; set; }
        public double HourlyRate { get; set; }
        public double ServiceCost { get; set; }
        public string ServiceCostInLocaleFormat {get;set;}
        public string Currency {get;set;}
        public string LocaleName {get;set;}

        public TimesheetServiceModel (string contractor, string serviceType, double hourlyRate, string currency, double monthlyHour, string localeName)
        {
            Contractor = contractor;
            ServiceType = serviceType;
            HourlyRate = hourlyRate;
            Currency = currency;
            MonthlyHour = monthlyHour;
            ServiceCost = MonthlyHour * HourlyRate;
            ServiceCostInLocaleFormat = ServiceCost.ToLocalNumber(localeName);
            LocaleName = localeName;
        }
    }

}