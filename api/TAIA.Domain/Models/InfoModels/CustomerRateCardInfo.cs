using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace TAIA.Domain.Models.InfoModels
{
    [Table("CustomerRateCards")]
    public class CustomerRateCardInfo
    {

        public CustomerRateCardInfo(int id, int projectID, string customerName, string agreementType, int positionID, string positionName, double rate,
                                      DateTime signoffDate, string currency, bool isDeleted = false)
        {
            ID = id;
            ProjectID = projectID;
            CustomerName = customerName;
            AgreementType = agreementType;
            PositionID = positionID;
            PositionName = positionName;
            Rate = rate;
            SignoffDate = signoffDate;
            Currency = currency;
            IsDeleted = isDeleted;
        }

        public int ID { get; set; }
        public int ProjectID { get; set; }
        public string CustomerName { get; set; }
        public string AgreementType { get; set; }
        public int PositionID { get; set; }
        public string PositionName { get; set; }
        public double Rate { get; set; }
        public DateTime SignoffDate { get; set; }
        public string Currency {get;set;}
        public bool IsDeleted { get; set; }

    }
}