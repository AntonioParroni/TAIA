using Microsoft.VisualBasic.CompilerServices;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TAIA.Api.Models
{
    public class AllPersonProjects
    {
        public AllPersonProjects(int id, string personName, string positionName, int positionID,
                                     IEnumerable<ProjectForPersonModel> projects, bool isDeleted = false)
        {
            ID = id;
            PersonName = personName;
            PositionName = positionName;
            PositionID = positionID;
            Projects = projects;
            IsDeleted = isDeleted;
        }

        public int ID { get; set; }
        public string PersonName { get; set; }
        public string PositionName {get;set;}
        public int PositionID { get; set; } 
        public IEnumerable<ProjectForPersonModel> Projects {get;set;}
        public bool IsDeleted {get;set;}
    }
}