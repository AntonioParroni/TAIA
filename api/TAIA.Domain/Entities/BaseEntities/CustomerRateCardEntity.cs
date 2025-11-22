using System;
using Dapper.Contrib.Extensions;

namespace TAIA.Domain.Entities.BaseEntities
{
    [Table("CustomerRateCards")]

    public class CustomerRateCardEntity : BaseEntity
    {
        public CustomerRateCardEntity(int id, int projectID, int positionID, double rate,
                                      DateTime signoffDate, bool isDeleted = false)
        {
            ID = id;
            ProjectID = projectID;
            PositionID = positionID;
            Rate = rate;
            SignoffDate = signoffDate;
            IsDeleted = isDeleted;
        }

        public int ProjectID { get; set; } // foreign key Project.ID
        public int PositionID { get; set; } // foreign key Position.ID
        public double Rate { get; set; }
        public DateTime SignoffDate { get; set; }
        public bool IsDeleted {get;set;}
    }
}
