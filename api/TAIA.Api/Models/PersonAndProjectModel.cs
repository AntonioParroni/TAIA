using System.ComponentModel.DataAnnotations;

namespace TAIA.Api.Models
{
    public class PersonAndProjectModel
    {
        public PersonAndProjectModel(int id, int personID, int projectID)
        {
            ID = id;
            PersonID = personID;
            ProjectID = projectID;
        }
        public int ID {get;set;}

        [Range(1, int.MaxValue, ErrorMessage = "Person not selected")]
        public int PersonID { get; set; } 
        [Range(1, int.MaxValue, ErrorMessage = "Project not selected")]
        public int ProjectID { get; set; } 
    }
}