using System.Globalization;
using System;
using System.Collections.Generic;
using TAIA.Domain.Extensions;

namespace TAIA.Domain.Models.FileModels
{
    public class InvoiceFileModel : PdfFileModel
    {
        public int InvoiceNumber { get; set;}
        public string InvoiceDate { get; set; }
        public string PaymentPeriod { get; set; }
        public string SignOffDate { get; set; }
        public string TotalPrice { get; set; }
        public string TotalBottom { get; set; }
        public int VatFree { get; set; }
        public string SalesTax { get; set; }
        public InvoiceCustomerDetailsModel CustomerDetails { get; set; }
        
        public InvoiceFileModel(InvoiceCustomerDetailsModel customerDetails,
            IEnumerable<InvoiceServicesModel> ratesServices, DateTime invoiceDate, int invoiceNumber)
        {
            InvoiceNumber = invoiceNumber;
            CustomerDetails = customerDetails;
            InvoiceDate = DateTime.Now.ToLocalDate(customerDetails.LocaleName);
            PaymentPeriod = (DateTime.Now.AddDays(customerDetails.PaidInDays)).ToLocalDate(customerDetails.LocaleName);
            SalesTax = (0.0).ToLocalNumber(customerDetails.LocaleName);
            double totalPrice = 0;
            foreach (var rates in ratesServices)
            {
                totalPrice += rates.Hours * rates.Rate;
                SignOffDate = rates.SignOffDate.ToLocalDate(customerDetails.LocaleName);
            }

            TotalPrice = totalPrice.ToLocalNumber(customerDetails.LocaleName);
            TotalBottom = TotalPrice;
            base.DocumentType = "Invoice";
            base.FileName = $"GreenM_Invoice#{InvoiceNumber}_Customer_{CustomerDetails.CustomerName}.pdf";
        }
    }
}