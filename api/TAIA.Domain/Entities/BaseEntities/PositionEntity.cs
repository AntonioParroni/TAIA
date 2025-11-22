using Dapper.Contrib.Extensions;

namespace TAIA.Domain.Entities.BaseEntities
{
    [Table("Positions")]
    public class PositionEntity : BaseEntity
    {
        public PositionEntity(int id, string positionName, bool isDeleted = false)
        {
            ID = id;
            PositionName = positionName;
            IsDeleted = isDeleted;
        }

        public string PositionName { get; set; }
        public bool IsDeleted {get;set;}
    }
}
