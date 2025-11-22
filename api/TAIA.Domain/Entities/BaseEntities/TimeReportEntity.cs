using System;
using System.Collections.Generic;
using Dapper.Contrib.Extensions;
using TableAttribute = System.ComponentModel.DataAnnotations.Schema.TableAttribute;

namespace TAIA.Domain.Entities.BaseEntities
{
    [TableAttribute("TimeReports")]
    public class TimeReportEntity : BaseEntity
    {
        public TimeReportEntity( string fileName, string formatType,
            DateTime uploadDate, string uploadedBy, List<ReportedHoursEntity> reportedHoursEntities)
        {
            FileName = fileName;
            FormatType = formatType;
            UploadDate = uploadDate;
            UploadedBy = uploadedBy;
            ReportedHoursEntities = reportedHoursEntities;
        }
        public TimeReportEntity(){}
        
        public int TimeReportID { get; set; }
        [Write(false)]
        public List<ReportedHoursEntity> ReportedHoursEntities { get; set; }
        public string FileName { get; set; }
        public string FormatType { get; set; }
        public DateTime UploadDate { get; set; }
        public string UploadedBy { get; set; }
    }
}
