using System.ComponentModel.DataAnnotations;

namespace TAIA.Api.Models
{
    public class PositionModel
    {
        public PositionModel(int id, string positionName, bool isDeleted = false)
        {
            ID = id;
            PositionName = positionName;
            IsDeleted = isDeleted;
        }

        public int ID { get; set; }
        [Required(ErrorMessage = "Position name required")]
        public string PositionName { get; set; }
        public bool IsDeleted {get;set;}
    }
}