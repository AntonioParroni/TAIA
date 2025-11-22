using System.ComponentModel.DataAnnotations;

namespace TAIA.Api.Models
{
    public class CustomerModel
    {
        public CustomerModel(int id, string customerName, string address, string phone, string bankName,
            string bankAddress1, string bankAddress2, string swift, string currency, int countryID, bool isDeleted = false)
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
            IsDeleted = isDeleted;
        }
        public int ID { get; set; }
         [Required (ErrorMessage = "Customer name required")]
        public string CustomerName { get; set; }
         [Required (ErrorMessage = "Address required")]
        public string Address { get; set; }
         [Required (ErrorMessage = "Phone required")]
        public string Phone { get; set; }
         [Required (ErrorMessage = "Bank name required")]
        public string BankName { get; set; }
         [Required (ErrorMessage = "Bank address1 required")]
        public string BankAddress1 { get; set; }
         [Required (ErrorMessage = "Bank address2 required")]
        public string BankAddress2 { get; set; }
         [Required (ErrorMessage = "SWIFT required")]
        public string SWIFT { get; set; }
         [Required (ErrorMessage = "Currency required")]
        public string Currency { get; set; }
         [Range(1, int.MaxValue, ErrorMessage = "Country not selected")]
        public int CountryID { get; set; }
        public bool IsDeleted {get;set;}
    }
}
