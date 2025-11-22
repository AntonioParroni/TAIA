using Dapper.Contrib.Extensions;

namespace TAIA.Domain.Entities.BaseEntities
{
    [Table("People")]
    public class PersonEntity : BaseEntity
    {
        public PersonEntity(int id, string personName, int positionID, bool isDeleted = false)
        {
            ID = id;
            PersonName = personName;
            PositionID = positionID;
            IsDeleted = isDeleted;
        }

        public string PersonName { get; set; }
        public int PositionID { get; set; } // foreign key Position.ID
        public bool IsDeleted {get;set;}
    }
}
