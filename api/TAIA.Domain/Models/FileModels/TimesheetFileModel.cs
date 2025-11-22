using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.Extensions;

namespace TAIA.Domain.Models.FileModels
{
    public class TimesheetFileModel : PdfFileModel
    {
        public string Month { get; set; }
        public string Year { get; set; }
        public string TotalSum { get; set; }
        public double TotalHours { get; set; }
        public string Currency { get; set; }
        public IEnumerable<TimesheetServiceModel> Services { get; set; }
        public CustomerEntity Customer { get; set; }
        public string PeriodStart { get; set; }
        public string PeriodEnd { get; set; }

        public TimesheetFileModel(IEnumerable<TimesheetServiceModel> services, DateTime periodStart, DateTime periodEnd,
            CustomerEntity customer, int timesheetNumber)
        {
            string localeName = services.FirstOrDefault()?.LocaleName??"en-US";

            PeriodStart = periodStart.ToLocalDate(localeName);
            PeriodEnd = periodEnd.ToLocalDate(localeName);

            var totalSum = 0.0;
            var totalHours = 0.0;
            Services = services;

            foreach (var service in services)
            {
                totalSum += service.ServiceCost;
                totalHours += service.MonthlyHour;
            }
            Customer = customer;
            Currency = customer.Currency;
            TotalSum = totalSum.ToLocalNumber(localeName);

            TotalHours = totalHours;
            base.DocumentType = "Timesheet";
            base.FileName = 
            $"GreenM_{Customer.CustomerName}_Timesheet#{timesheetNumber}_{PeriodStart}-{PeriodEnd}.pdf";
        }
    }
}