using System;
using System.ComponentModel.DataAnnotations;

namespace TAIA.Domain.Models.InputModels
{
    public class TimesheetInputPdfModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Customer ID")]
        public int CustomerId { get; set; }
        [Required (ErrorMessage = "Start date required")]
        public DateTime StartDate { get; set; }
        [Required (ErrorMessage = "End date required")]
        public DateTime EndDate { get; set; }
    }
}