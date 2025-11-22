using System;
using System.ComponentModel.DataAnnotations;

namespace TAIA.Api.Models
{
    public class CustomerRateCardModel
    {
        public CustomerRateCardModel(int id, int projectID, int positionID, double rate,
                                      DateTime signoffDate, bool isDeleted = false)
        {
            ID = id;
            ProjectID = projectID;
            PositionID = positionID;
            Rate = rate;
            SignoffDate = signoffDate;
            IsDeleted = isDeleted;
        }
        public int ID {get;set;}
        [Range(1, int.MaxValue, ErrorMessage = "Project not selected")]
        public int ProjectID { get; set; } 
        [Range(1, int.MaxValue, ErrorMessage = "Position not selected")]
        public int PositionID { get; set; } 
        [Range(1, int.MaxValue, ErrorMessage = "Rate can not be less then 1")]
        public double Rate { get; set; }
        [Required (ErrorMessage = "Sign off date required")]
        public DateTime SignoffDate { get; set; }
        public bool IsDeleted {get;set;}
    }
}