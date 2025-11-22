using System.ComponentModel.DataAnnotations.Schema;

namespace TAIA.Domain.Models.InfoModels
{
    public class CustomerInfo
    {
        public CustomerInfo(int id, string customerName, string address, string phone, string bankName,
            string bankAddress1, string bankAddress2, string swift, string currency, int countryID, string country,
            string localeName, bool isDeleted = false)
        {
            ID = id;
            CustomerName = customerName;
            Address = address;
            Phone = phone;
            BankName = bankName;
            BankAddress1 = bankAddress1;
            BankAddress2 = bankAddress2;
            SWIFT = swift;
            Currency = currency;
            CountryID = countryID;
            Country = country;
            LocaleName = localeName;
            IsDeleted = isDeleted;
        }

        public int ID { get; set; }
        public string CustomerName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string BankName { get; set; }
        public string BankAddress1 { get; set; }
        public string BankAddress2 { get; set; }
        public string SWIFT { get; set; }
        public string Currency { get; set; }
        public int CountryID { get; set; }
        public string Country {get;set;}
        public string LocaleName {get;set;}
        public bool IsDeleted {get;set;}
    
    }
}