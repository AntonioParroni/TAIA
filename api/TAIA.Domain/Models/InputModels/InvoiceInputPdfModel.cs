using System;
using System.ComponentModel.DataAnnotations;

namespace TAIA.Domain.Models.InputModels
{
    public class InvoiceInputPdfModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Customer ID")]
        public int CustomerId { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Invoice number")]
        public int InvoiceNumber { get; set; }
        [Required (ErrorMessage = "Invoice date required")]
        public DateTime InvoiceDate { get; set; }
        [Required (ErrorMessage = "Start date required")]
        public DateTime StartDate { get; set; }
        [Required (ErrorMessage = "End date required")]
        public DateTime EndDate { get; set; }
    }
}