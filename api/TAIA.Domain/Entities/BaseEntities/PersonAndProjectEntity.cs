using Dapper.Contrib.Extensions;

namespace TAIA.Domain.Entities.BaseEntities
{
    [Table("PeopleAndProjects")]

    public class PersonAndProjectEntity : BaseEntity
    {
        public PersonAndProjectEntity(int id, int personID, int projectID, bool isDeleted = false)
        {
            ID = id;
            PersonID = personID;
            ProjectID = projectID;
            IsDeleted = isDeleted;
        }

        public int PersonID { get; set; } // foreign key Person.ID
        public int ProjectID { get; set; } // foreign key Project.ID
        public bool IsDeleted {get;set;}
    }
}
