using System.ComponentModel.DataAnnotations.Schema;

namespace TAIA.Domain.Models.InfoModels
{
    [Table("People")]
    public class PersonInfo
    {
        public PersonInfo(int id, string personName, int positionID, string positionName, int projectID, string agreementType, bool isDeleted = false)
        {
            ID = id;
            PersonName = personName;
            PositionID = positionID;
            PositionName = positionName;
            ProjectID = projectID;
            AgreementType = agreementType;
            IsDeleted = isDeleted;
        }

        public int ID {get;set;}
        public string PersonName { get; set; }
        public int PositionID { get; set; }
        public string PositionName {get;set;}
        public int ProjectID {get;set;}
        public string AgreementType {get;set;}
        public bool IsDeleted {get;set;}
    }
    
}