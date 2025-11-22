using System.ComponentModel.DataAnnotations;

namespace TAIA.Api.Models
{
    public class PersonModel
    {
        public PersonModel(int id, string personName, int positionID, bool isDeleted = false)
        {
            ID = id;
            PersonName = personName;
            PositionID = positionID;
            IsDeleted = isDeleted;
        }

        public int ID { get; set; }
        [Required (ErrorMessage = "Person name required")]
        public string PersonName { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Position not selected")]
        public int PositionID { get; set; } 
        public bool IsDeleted {get;set;}
    }
}