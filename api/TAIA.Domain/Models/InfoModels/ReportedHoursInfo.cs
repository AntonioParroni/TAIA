using System;
namespace TAIA.Domain.Models.InfoModels
{
    public class ReportedHoursInfo
    {
        public string Customer {get;set;}
        public string AgreementType {get;set;}
        public string TimeReport {get;set;}
        public string Person {get;set;}
        public double Hours {get;set;}
        public DateTime Date {get;set;} 

        public ReportedHoursInfo(string customer, string agreementType, string timeReport,
                                 string person, double hours, DateTime date){
            Customer = customer;
            AgreementType = agreementType;
            TimeReport = timeReport;
            Person = person;
            Hours = hours;
            Date = date;
        }
    }
}