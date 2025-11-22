using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace TAIA.Domain.Entities.BaseEntities
{
    [Table("ReportedHours")]
    public class ReportedHoursEntity : BaseEntity
    {
        public ReportedHoursEntity(int personID, int projectID,
            DateTime workDate, double hours)
        {
            PersonID = personID;
            ProjectID = projectID;
            WorkDate = workDate;
            Hours = hours;
        }
        
        public int TimeReportID { get; set; }
        public int PersonID { get; set; }
        public int ProjectID { get; set; }
        public DateTime WorkDate { get; set; }
        public double Hours { get; set; }
    }
}
