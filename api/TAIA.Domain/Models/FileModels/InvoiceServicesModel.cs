using System;

namespace TAIA.Domain.Models.FileModels
{
    public class InvoiceServicesModel
    {
        public string PersonName { get; set; }
        public string AgreementType { get; set; }
        public string PositionName { get; set; }
        public double Rate { get; set; }
        public DateTime SignOffDate { get; set; }
        public double Hours {get;set;}
        
        public InvoiceServicesModel (string personName, string agreementType, string positionName, double rate, DateTime signOffDate, double hours)
        {
            PersonName = personName;
            AgreementType = agreementType;
            PositionName = positionName;
            Rate = rate;
            SignOffDate = signOffDate;
            Hours = hours;
        }
    }

}