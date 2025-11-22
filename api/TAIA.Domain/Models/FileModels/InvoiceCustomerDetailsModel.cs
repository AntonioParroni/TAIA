using System;

namespace TAIA.Domain.Models.FileModels
{
    public class InvoiceCustomerDetailsModel
    {
        public int PaidInDays { get; set; }
        public string CustomerName {get;set;}
        public string CustomerAddress {get;set;}
        public string CustomerPhone {get;set;}
        public string BankName {get;set;}
        public string BankAddress1 {get;set;}
        public string BankAddress2 {get;set;}
        public string Swift {get;set;}
        public string Currency { get; set; }
        public string Country { get; set; }
        public string LocaleName {get;set;}

        public InvoiceCustomerDetailsModel (int paidInDays, 
            string customerName, string address, string phone,
            string bankName, string bankAddress1, string bankAddress2, string swift, string currency, string country, string localeName
        )
        {
            PaidInDays = paidInDays;
            CustomerName = customerName;
            CustomerAddress = address;
            CustomerPhone = phone;
            BankName = bankName;
            BankAddress1 = bankAddress1;
            BankAddress2 = bankAddress2;
            Swift = swift;
            Currency = currency;
            Country = country;
            LocaleName = localeName;
        }
    }

}